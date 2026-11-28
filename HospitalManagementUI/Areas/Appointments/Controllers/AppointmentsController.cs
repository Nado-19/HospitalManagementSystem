using Microsoft.AspNetCore.Authorization;
using HospitalManagementUI.Areas.Appointments.Models;
using HospitalManagementUI.Areas.Doctors.Models;
using HospitalManagementUI.Areas.Patients.Models;
using HospitalManagementUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Areas.Appointments.Controllers
{
    [Area("Appointments")]
    [Authorize(Roles = "Admin,Receptionist")]
    public class AppointmentsController : Controller
    {
        private readonly HttpClient _httpClient;

        public AppointmentsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory
                .CreateClient("HospitalAPI");
        }

        // =========================================
        // GET: Display Appointments
        // =========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var appointments = new List<Appointment>();
            var patients = new List<Patient>();
            var doctors = new List<Doctor>();

            try
            {
                appointments = await _httpClient
                    .GetFromJsonAsync<List<Appointment>>(
                        "api/Appointments")
                    ?? new List<Appointment>();

                patients = await _httpClient
                    .GetFromJsonAsync<List<Patient>>(
                        "api/Patients")
                    ?? new List<Patient>();

                doctors = await _httpClient
                    .GetFromJsonAsync<List<Doctor>>(
                        "api/Doctors")
                    ?? new List<Doctor>();
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API. " +
                    "Please check that both projects are running.";
            }
            catch (JsonException)
            {
                TempData["Error"] =
                    "Could not read appointment data.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Please try again.";
            }

            ViewBag.Patients = patients;
            ViewBag.Doctors = doctors;

            return View(appointments);
        }

        // =========================================
        // GET: Available Appointment Slots
        // =========================================

        [HttpGet]
        public async Task<IActionResult> GetAvailableSlots(
            [FromQuery] int doctorId,
            [FromQuery] DateOnly? date)
        {
            if (doctorId <= 0 || !date.HasValue)
            {
                return BadRequest(new
                {
                    message =
                        "Please select a doctor and a valid date."
                });
            }

            try
            {
                var selectedDate = date.Value.ToString(
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);

                var apiUrl =
                    $"api/Doctors/{doctorId}/slots?date={selectedDate}";

                using var response =
                    await _httpClient.GetAsync(apiUrl);

                if (!response.IsSuccessStatusCode)
                {
                    var message =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Could not load available times.");

                    return StatusCode(
                        (int)response.StatusCode,
                        new
                        {
                            message
                        });
                }

                var responseBody = await response.Content
                    .ReadAsStringAsync();

                return Content(
                    responseBody,
                    "application/json");
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message =
                        "Could not connect to Hospital API."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message =
                        "The request timed out. Please try again."
                });
            }
        }

        // =========================================
        // POST: Create Appointment
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [FromForm] int PatientId,
            [FromForm] int DoctorId,
            [FromForm] string AppointmentDate,
            [FromForm] string Status,
            [FromForm] string? Notes)
        {
            if (PatientId <= 0 || DoctorId <= 0)
            {
                TempData["Error"] =
                    "Please select a patient and a doctor.";

                return RedirectToAction(nameof(Index));
            }

            if (!DateTime.TryParseExact(
                AppointmentDate,
                "yyyy-MM-ddTHH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var appointmentDate))
            {
                TempData["Error"] =
                    "Please select a valid appointment date and time.";

                return RedirectToAction(nameof(Index));
            }

            if (appointmentDate < DateTime.Now)
            {
                TempData["Error"] =
                    "Appointment date cannot be in the past.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var request = new
                {
                    PatientId,
                    DoctorId,
                    AppointmentDate = appointmentDate,
                    Status = "Booked",
                    Notes = Notes ?? ""
                };

                using var response =
                    await _httpClient.PostAsJsonAsync(
                        "api/Appointments",
                        request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Appointment added successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to add appointment.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Reload the page " +
                    "before trying again.";
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // POST: Edit Appointment
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromForm] int Id,
            [FromForm] int PatientId,
            [FromForm] int DoctorId,
            [FromForm] string AppointmentDate,
            [FromForm] string Status,
            [FromForm] string? Notes)
        {
            if (Id <= 0 || PatientId <= 0 || DoctorId <= 0)
            {
                TempData["Error"] =
                    "Invalid appointment information.";

                return RedirectToAction(nameof(Index));
            }

            if (!DateTime.TryParseExact(
                AppointmentDate,
                "yyyy-MM-ddTHH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var appointmentDate))
            {
                TempData["Error"] =
                    "Please select a valid appointment date and time.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var request = new
                {
                    Id,
                    PatientId,
                    DoctorId,
                    AppointmentDate = appointmentDate,

                    Status = Status == "Scheduled"
                        ? "Booked"
                        : Status,

                    Notes = Notes ?? ""
                };

                using var response =
                    await _httpClient.PutAsJsonAsync(
                        $"api/Appointments/{Id}",
                        request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Appointment updated successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to update appointment.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Reload the page " +
                    "before trying again.";
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // POST: Update Appointment Status
        // Connect to PATCH API
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id,
            string status)
        {
            if (id <= 0 ||
                string.IsNullOrWhiteSpace(status))
            {
                TempData["Error"] =
                    "Invalid appointment status information.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response =
                    await _httpClient.PatchAsJsonAsync(
                        $"api/Appointments/{id}/status",
                        new
                        {
                            Status = status
                        });

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Appointment status updated successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to update appointment status.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Reload the page " +
                    "before trying again.";
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================
        // POST: Delete Appointment
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["Error"] =
                    "Invalid appointment ID.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response =
                    await _httpClient.DeleteAsync(
                        $"api/Appointments/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Appointment deleted successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to delete appointment.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Reload the page " +
                    "before trying again.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}