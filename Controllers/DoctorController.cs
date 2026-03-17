using ClinicQueueWeb.Models;
using ClinicQueueWeb.Services;
using ClinicQueueWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ClinicQueueWeb.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly IApiService _apiService;

        public DoctorController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        public async Task<IActionResult> TodayQueue()
        {
            try
            {
                var queue = await _apiService.GetAsync<List<QueueItem>>("/doctor/queue");
                return View(queue ?? new List<QueueItem>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Failed to load today's queue. " + ex.Message;
                return View(new List<QueueItem>());
            }
        }

        [HttpGet]
        public IActionResult AddPrescription(int appointmentId)
        {
            ViewBag.AppointmentId = appointmentId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddPrescription(int appointmentId, AddPrescriptionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AppointmentId = appointmentId;
                return View(model);
            }

            try
            {
                await _apiService.PostAsync<object>($"/prescriptions/{appointmentId}", new
                {
                    medicines = model.Medicines.Select(m => new { 
                        name = m.Name, 
                        dosage = m.Dosage, 
                        duration = m.Duration 
                    }).ToList(),
                    notes = model.Notes ?? "" // Fix: Backend fails on null notes
                });
                TempData["SuccessMessage"] = "Prescription added successfully.";
                return RedirectToAction("TodayQueue");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Failed to add prescription. " + ex.Message);
                ViewBag.AppointmentId = appointmentId;
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddReport(int appointmentId, AddReportViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AppointmentId = appointmentId;
                return View(model);
            }

            try
            {
                await _apiService.PostAsync<object>($"/reports/{appointmentId}", new
                {
                    diagnosis = model.Diagnosis ?? "",
                    testRecommended = model.TestRecommended ?? "",
                    remarks = model.Remarks ?? ""
                });
                TempData["SuccessMessage"] = "Report added successfully.";
                return RedirectToAction("TodayQueue");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Failed to add report. " + ex.Message);
                ViewBag.AppointmentId = appointmentId;
                return View(model);
            }
        }
    }
}
