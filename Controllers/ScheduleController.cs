using Microsoft.AspNetCore.Mvc;
using VendingNetwork.Web.Models;
using VendingNetwork.Web.Services;
namespace VendingNetwork.Web.Controllers
{
    public class ScheduleController : Controller
    {
        private readonly ApiService _api;
        private readonly LocalizationService _loc;
        public ScheduleController(ApiService api, LocalizationService loc)
        {
            _api = api;
            _loc = loc;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.Loc = _loc;
            var employees = await _api.GetUsersAsync();
            var machines = await _api.GetMachinesAsync();
            var orders = await _api.GetWorkOrdersAsync();
            var loadMap = orders
                .Where(o => o.EmployeeId.HasValue)
                .GroupBy(o => o.EmployeeId.Value)
                .ToDictionary(g => g.Key, g => g.Count());
            ViewBag.LoadMap = loadMap;
            ViewBag.Employees = employees;
            ViewBag.Machines = machines;
            ViewBag.WorkOrders = orders;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrder(WorkOrder order)
        {
            ViewBag.Loc = _loc;
            if (order.Priority == "Авария")
                order.ScheduledDate = DateTime.Now.Date;
            if (order.EmployeeId.HasValue)
            {
                var allOrders = await _api.GetWorkOrdersAsync();
                int dayTasks = allOrders.Count(o =>
                    o.EmployeeId == order.EmployeeId &&
                    o.ScheduledDate.Date == order.ScheduledDate.Date
                );
                if (dayTasks >= 4)
                {
                    TempData["Error"] = _loc["Overload4"];
                    return RedirectToAction("Index");
                }
                var weekStart = order.ScheduledDate.AddDays(-(int)order.ScheduledDate.DayOfWeek + 1);
                var weekEnd = weekStart.AddDays(7);
                int weekTasks = allOrders.Count(o =>
                    o.EmployeeId == order.EmployeeId &&
                    o.ScheduledDate >= weekStart &&
                    o.ScheduledDate < weekEnd
                );
                if (weekTasks >= 15)
                {
                    TempData["Error"] = _loc["Overload15"];
                    return RedirectToAction("Index");
                }
            }
            var (ok, msg) = await _api.CreateWorkOrderAsync(order);
            if (!ok)
                TempData["Error"] = _loc["Error"] + ": " + msg;
            else
                TempData["Success"] = _loc["OrderCreated"];
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> EditOrder(WorkOrder order)
        {
            ViewBag.Loc = _loc;
            var (ok, msg) = await _api.UpdateWorkOrderAsync(order);
            TempData[ok ? "Success" : "Error"] = ok ? _loc["OrderUpdated"] : msg;
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> SaveSchedule(List<int>? orderIds)
        {
            ViewBag.Loc = _loc;
            if (orderIds == null || !orderIds.Any())
            {
                var all = await _api.GetWorkOrdersAsync();
                orderIds = all.Where(o => o.Status == "Новая").Select(o => o.Id).ToList();
            }
            var (ok, msg) = await _api.SaveScheduleAsync(orderIds);
            if (ok)
                TempData["Success"] = _loc["ScheduleSaved"];
            else
                TempData["Error"] = msg;
            return RedirectToAction("Index");
        }
    }
}