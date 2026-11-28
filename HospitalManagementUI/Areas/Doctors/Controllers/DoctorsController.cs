using Microsoft.AspNetCore.Authorization;
using HospitalManagementUI.Areas.Departments.Models;
using HospitalManagementUI.Areas.Doctors.Models;
using HospitalManagementUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Areas.Doctors.Controllers
{
    [Area("Doctors")]
    [Authorize(Roles = "Admin,Receptionist")]
    public class DoctorsController : Controller
    {
        private readonly HttpClient _httpClient;

        public DoctorsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory
                .CreateClient("HospitalAPI");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var doctors = new List<Doctor>();
            var departments = new List<Department>();

            try
            {
                doctors = await _httpClient
                    .GetFromJsonAsync<List<Doctor>>(
                        "api/Doctors")
                    ?? new List<Doctor>();

                departments = await _httpClient
                    .GetFromJsonAsync<List<Department>>(
                        "api/Departments")
                    ?? new List<Department>();
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not load data from Hospital API. " +
                    "Please make sure the API is running.";
            }
            catch (JsonException)
            {
                TempData["Error"] =
                    "Could not read doctor or department data.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Please try again.";
            }

            ViewBag.Departments = departments;

            return View(doctors);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (!ValidateDoctor(doctor))
            {
                return RedirectToAction(nameof(Index));
            }

            var request = new
            {
                Name = doctor.Name.Trim(),
                Specialization = doctor.Specialization.Trim(),
                Phone = doctor.Phone?.Trim() ?? string.Empty,
                Email = string.IsNullOrWhiteSpace(doctor.Email)
                    ? null
                    : doctor.Email.Trim(),
                doctor.DepartmentId
            };

            try
            {
                using var response = await _httpClient
                    .PostAsJsonAsync("api/Doctors", request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Doctor added successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to add doctor.");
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

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Doctor doctor)
        {
            if (doctor.Id <= 0)
            {
                TempData["Error"] =
                    "Invalid doctor ID.";

                return RedirectToAction(nameof(Index));
            }

            if (!ValidateDoctor(doctor))
            {
                return RedirectToAction(nameof(Index));
            }

            var request = new
            {
                Name = doctor.Name.Trim(),
                Specialization = doctor.Specialization.Trim(),
                Phone = doctor.Phone?.Trim() ?? string.Empty,
                Email = string.IsNullOrWhiteSpace(doctor.Email)
                    ? null
                    : doctor.Email.Trim(),
                doctor.DepartmentId
            };

            try
            {
                using var response = await _httpClient
                    .PutAsJsonAsync(
                        $"api/Doctors/{doctor.Id}",
                        request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Doctor updated successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to update doctor.");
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

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["Error"] =
                    "Invalid doctor ID.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response = await _httpClient
                    .DeleteAsync($"api/Doctors/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Doctor deleted successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to delete doctor.");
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

        private bool ValidateDoctor(Doctor doctor)
        {
            if (string.IsNullOrWhiteSpace(doctor.Name))
            {
                TempData["Error"] =
                    "Doctor name is required.";

                return false;
            }

            if (doctor.Name.Trim().Length > 100)
            {
                TempData["Error"] =
                    "Doctor name cannot exceed 100 characters.";

                return false;
            }

            if (string.IsNullOrWhiteSpace(
                doctor.Specialization))
            {
                TempData["Error"] =
                    "Specialization is required.";

                return false;
            }

            if (doctor.Specialization.Trim().Length > 100)
            {
                TempData["Error"] =
                    "Specialization cannot exceed 100 characters.";

                return false;
            }

            if (doctor.DepartmentId <= 0)
            {
                TempData["Error"] =
                    "Please select a department.";

                return false;
            }

            if (doctor.Phone?.Trim().Length > 20)
            {
                TempData["Error"] =
                    "Phone cannot exceed 20 characters.";

                return false;
            }

            if (!string.IsNullOrWhiteSpace(doctor.Email))
            {
                var email = doctor.Email.Trim();

                if (email.Length > 150)
                {
                    TempData["Error"] =
                        "Email cannot exceed 150 characters.";

                    return false;
                }

                if (!new EmailAddressAttribute().IsValid(email))
                {
                    TempData["Error"] =
                        "Please enter a valid email address.";

                    return false;
                }
            }

            return true;
        }
    }
}