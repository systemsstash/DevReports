using System.Diagnostics;
using DxCoreReportViewer25.Models;
using Microsoft.AspNetCore.Mvc;

namespace DxCoreReportViewer25.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult UserKeyCardReport()
        {
            return View();
        }

        public IActionResult UserGroupReport()
        {
            return View();
        }

        public IActionResult VendingMachineReport()
        {
            return View();
        }

        public IActionResult CashierReport()
        {
            return View();
        }

        public IActionResult KeyCardMain()
        {
            return View();
        }

        public IActionResult TaxByCostCenterMain()
        {
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
