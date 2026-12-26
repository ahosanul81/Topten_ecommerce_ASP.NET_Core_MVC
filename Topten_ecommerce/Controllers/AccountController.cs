using Microsoft.AspNetCore.Mvc;
using System.Runtime.Intrinsics.Arm;
using Topten_ecommerce.Helper;
using Topten_ecommerce.Models.ViewModel;

namespace Topten_ecommerce.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM lvm)
        {
            LoginVM u = HttpContext.Session.GetObject<LoginVM>("user");
            if (u != null)
            {
                if (u.Email != lvm.Email)
                {
                    TempData["msg"] = "Email is not matched";
                    return View(lvm);
                }
                if (u.Password != lvm.Password)
                {
                    TempData["msg"] = "Password is not matched";
                    return View(lvm);
                }
            }
     
            TempData["msg"] = "Login successfully";
            return View(lvm);
        }

        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(RegisterVM rvm)
        {
            string msg = "";
            if (ModelState.IsValid)
            {
                HttpContext.Session.SetObject("user", rvm);
                TempData["msg"] = "Registered Successfully";
                return Redirect("/Home/Index");
            }

            return View(rvm);
        }
    }
}
