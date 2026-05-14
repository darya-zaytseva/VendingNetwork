using Microsoft.AspNetCore.Mvc;
using VendingNetwork.Web.Services;
namespace VendingNetwork.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly LocalizationService _loc;
        public HomeController(LocalizationService loc) => _loc = loc;
        public IActionResult Index()
        {
            ViewBag.Loc = _loc;
            return View();
        }
    }
}