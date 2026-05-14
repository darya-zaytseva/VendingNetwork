using Microsoft.AspNetCore.Mvc;
using System.Text;
using VendingNetwork.Web.Models;
using VendingNetwork.Web.Services;
namespace VendingNetwork.Web.Controllers
{
    public class MachinesController : Controller
    {
        private readonly ApiService _api;
        private readonly LocalizationService _loc;
        public MachinesController(ApiService api, LocalizationService loc)
        {
            _api = api;
            _loc = loc;
        }
        public async Task<IActionResult> Index(
            string? filterName,
            string? filterStatus,
            int page = 1,
            int pageSize = 10)
        {
            ViewBag.Loc = _loc;
            var all = await _api.GetMachinesAsync();
            if (!string.IsNullOrWhiteSpace(filterName))
                all = all.Where(m =>
                    m.Name.Contains(filterName, StringComparison.OrdinalIgnoreCase) ||
                    m.ModelName.Contains(filterName, StringComparison.OrdinalIgnoreCase) ||
                    m.SerialNumber.Contains(filterName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            if (!string.IsNullOrWhiteSpace(filterStatus))
                all = all.Where(m => m.Status == filterStatus).ToList();
            int total = all.Count;
            var paged = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            ViewBag.TotalRecords = total;
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.FilterName = filterName;
            ViewBag.FilterStatus = filterStatus;
            return View(paged);
        }
        [HttpPost]
        public async Task<IActionResult> UploadCsv(IFormFile csvFile)
        {
            ViewBag.Loc = _loc;
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["Error"] = "Файл не выбран";
                return RedirectToAction("Index");
            }
            if (!csvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Неверный формат. Требуется файл .csv";
                return RedirectToAction("Index");
            }
            var errors = new List<string>();
            int lineNum = 0;
            int validRows = 0;
            using var ms = new MemoryStream();
            await csvFile.CopyToAsync(ms);
            ms.Position = 0;
            using var reader = new StreamReader(ms, Encoding.UTF8);
            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                lineNum++;
                if (lineNum == 1) continue;
                var parts = line.Split(';');
                if (parts.Length < 6)
                {
                    errors.Add($"Строка {lineNum}: меньше 6 полей");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
                {
                    errors.Add($"Строка {lineNum}: пустое название или серийный номер");
                    continue;
                }
                validRows++;
            }
            csvFile.OpenReadStream().Position = 0;
            var response = await _api.ImportCsvAsync(csvFile.OpenReadStream(), csvFile.FileName);
            var result = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = $"Импортировано строк: {validRows}";
                if (errors.Any())
                    TempData["Warning"] = "Проблемные строки:<br/>" + string.Join("<br/>", errors.Take(10));
            }
            else
            {
                TempData["Error"] = "Ошибка API: " + result;
            }
            return RedirectToAction("Index");
        }
    }
}