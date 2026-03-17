using ClinicQueueWeb.Models;
using ClinicQueueWeb.Services;
using ClinicQueueWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueueWeb.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IApiService _apiService;

        public AdminController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public async Task<IActionResult> ClinicInfo()
        {
            try
            {
                var clinic = await _apiService.GetAsync<ClinicInfo>("/admin/clinic");
                return View(clinic);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Failed to load clinic info. " + ex.Message;
                return View(new ClinicInfo());
            }
        }

        public async Task<IActionResult> UsersList()
        {
            try
            {
                var users = await _apiService.GetAsync<List<User>>("/admin/users");
                return View(users ?? new List<User>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Failed to load users. " + ex.Message;
                return View(new List<User>());
            }
        }

        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _apiService.PostAsync<object>("/admin/users", new
                {
                    name = model.Name,
                    email = model.Email,
                    password = model.Password,
                    role = model.Role.ToLower()
                });
                TempData["SuccessMessage"] = "User created successfully.";
                return RedirectToAction("UsersList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Failed to create user. " + ex.Message);
                return View(model);
            }
        }
    }
}
