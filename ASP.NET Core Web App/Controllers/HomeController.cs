using System.Diagnostics;
using ASP.NET_Core_Web_App.Models;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_Core_Web_App.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // ✅ Новий розділ: Сертифікати
        public IActionResult Certificates()
        {
            return View();
        }

        // ✅ Новий розділ: Контакти
        public IActionResult Contact()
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
