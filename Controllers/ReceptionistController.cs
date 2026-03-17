using ClinicQueueWeb.Models;
using ClinicQueueWeb.Services;
using ClinicQueueWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueueWeb.Controllers
{
    [Authorize(Roles = "Receptionist")]
    public class ReceptionistController : Controller
    {
        private readonly IApiService _apiService;

        public ReceptionistController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public async Task<IActionResult> DailyQueue(DateTime? date)
        {
            try
            {
                var queryDate = date ?? DateTime.Today;
                ViewBag.SelectedDate = queryDate.ToString("yyyy-MM-dd");
                var queue = await _apiService.GetAsync<List<QueueItem>>($"/queue?date={queryDate:yyyy-MM-dd}");
                return View(queue ?? new List<QueueItem>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Failed to load queue. " + ex.Message;
                return View(new List<QueueItem>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQueueStatus(int id, string status, DateTime? returnDate)
        {
            try
            {
                await _apiService.PatchAsync<object>($"/queue/{id}", new { status = status });
                TempData["SuccessMessage"] = "Status updated successfully.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to update status. " + ex.Message;
            }

            return RedirectToAction("DailyQueue", new { date = returnDate?.ToString("yyyy-MM-dd") });
        }
    }
}
