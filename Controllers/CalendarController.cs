using Microsoft.AspNetCore.Mvc;
using VendingNetwork.Web.Services;
namespace VendingNetwork.Web.Controllers
{
    public class CalendarController : Controller
    {
        private readonly ApiService _api;
        private readonly LocalizationService _loc;
        public CalendarController(ApiService api, LocalizationService loc)
        {
            _api = api;
            _loc = loc;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.Loc = _loc;
            ViewBag.Machines = await _api.GetMachinesAsync();
            return View();
        }
    }
}