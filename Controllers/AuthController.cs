using ClinicQueueWeb.Models;
using ClinicQueueWeb.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using System.Text;
using ClinicQueueWeb.Services;

namespace ClinicQueueWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public AuthController(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _httpClient.BaseAddress = new Uri(_configuration["ApiSettings:BaseUrl"]);
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToRoleDashboard();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var json = JsonSerializer.Serialize(new { email = model.Email, password = model.Password });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var responseData = await response.Content.ReadAsStringAsync();
                    var loginResult = JsonSerializer.Deserialize<LoginResponse>(responseData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    string normalizedRole = string.IsNullOrEmpty(loginResult.User.Role) ? string.Empty : char.ToUpper(loginResult.User.Role[0]) + loginResult.User.Role.Substring(1).ToLower();

                    HttpContext.Session.SetString("JWTToken", loginResult.Token);
                    HttpContext.Session.SetString("UserName", loginResult.User.Name);
                    HttpContext.Session.SetString("UserRole", normalizedRole);

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, loginResult.User.Name),
                        new Claim(ClaimTypes.Email, loginResult.User.Email),
                        new Claim(ClaimTypes.Role, normalizedRole),
                        new Claim("UserId", loginResult.User.Id.ToString())
                    };

                    if (loginResult.User.ClinicId.HasValue)
                    {
                        claims.Add(new Claim("ClinicId", loginResult.User.ClinicId.Value.ToString()));
                    }

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true
                    };

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

                    return RedirectToRoleDashboard(normalizedRole);
                }

                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while logging in: " + ex.Message);
            }

            return View(model);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        private IActionResult RedirectToRoleDashboard(string role = null)
        {
            role ??= User.FindFirstValue(ClaimTypes.Role);
            return role?.ToLower() switch
            {
                "admin" => RedirectToAction("Dashboard", "Admin"),
                "doctor" => RedirectToAction("Dashboard", "Doctor"),
                "receptionist" => RedirectToAction("Dashboard", "Receptionist"),
                "patient" => RedirectToAction("Dashboard", "Patient"),
                _ => RedirectToAction("Login", "Auth")
            };
        }
    }
}
