using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ClinicQueueWeb.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return RedirectToAction("Login", "Auth");
            }

            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            
            return role switch
            {
                "Admin" => RedirectToAction("Dashboard", "Admin"),
                "Receptionist" => RedirectToAction("Dashboard", "Receptionist"),
                "Doctor" => RedirectToAction("Dashboard", "Doctor"),
                "Patient" => RedirectToAction("Dashboard", "Patient"),
                _ => RedirectToAction("Login", "Auth")
            };
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
