using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Topten_ecommerce.Helper;
using Topten_ecommerce.Models;
using Topten_ecommerce.Models.ViewModel;

namespace Topten_ecommerce.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.User = HttpContext.Session.GetObject<LoginVM>("user");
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
