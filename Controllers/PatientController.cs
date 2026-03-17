using ClinicQueueWeb.Models;
using ClinicQueueWeb.Services;
using ClinicQueueWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicQueueWeb.Controllers
{
    [Authorize(Roles = "Patient")]
    public class PatientController : Controller
    {
        private readonly IApiService _apiService;

        public PatientController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        public IActionResult BookAppointment()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> BookAppointment(BookAppointmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var appointment = await _apiService.PostAsync<Appointment>("/appointments", new
                {
                    appointmentDate = model.AppointmentDate.ToString("yyyy-MM-dd"),
                    timeSlot = model.TimeSlot
                });

                TempData["SuccessMessage"] = "Appointment booked successfully.";
                return RedirectToAction("MyAppointments");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Failed to book appointment. " + ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> MyAppointments()
        {
            try
            {
                var appointments = await _apiService.GetAsync<List<Appointment>>("/appointments/my");
                return View(appointments ?? new List<Appointment>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Failed to load appointments. " + ex.Message;
                return View(new List<Appointment>());
            }
        }

        public async Task<IActionResult> AppointmentDetails(int id)
        {
            try
            {
                var appointment = await _apiService.GetAsync<Appointment>($"/appointments/{id}");
                return View(appointment);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Failed to load appointment details. " + ex.Message;
                return RedirectToAction("MyAppointments");
            }
        }

        public async Task<IActionResult> MyPrescriptions()
        {
            try
            {
                var prescriptions = await _apiService.GetAsync<List<Prescription>>("/prescriptions/my");
                return View(prescriptions ?? new List<Prescription>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Failed to load prescriptions. " + ex.Message;
                return View(new List<Prescription>());
            }
        }

        public async Task<IActionResult> MyReports()
        {
            try
            {
                var reports = await _apiService.GetAsync<List<Report>>("/reports/my");
                return View(reports ?? new List<Report>());
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Failed to load reports. " + ex.Message;
                return View(new List<Report>());
            }
        }
    }
}
