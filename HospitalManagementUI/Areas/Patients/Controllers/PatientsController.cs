using Microsoft.AspNetCore.Authorization;
using HospitalManagementUI.Areas.Patients.Models;
using HospitalManagementUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Areas.Patients.Controllers
{
    [Area("Patients")]
    [Authorize(Roles = "Admin,Receptionist")]
    public class PatientsController : Controller
    {
        private readonly HttpClient _httpClient;

        public PatientsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory
                .CreateClient("HospitalAPI");
        }

        // GET: Search and Pagination
        [HttpGet]
        public async Task<IActionResult> Index(
            string? search = null,
            int page = 1)
        {
            const int pageSize = 10;

            search = search?.Trim() ?? string.Empty;

            if (page < 1)
            {
                page = 1;
            }

            var model = new PatientPaginationViewModel
            {
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            try
            {
                var encodedSearch =
                    Uri.EscapeDataString(search);

                var url =
                    $"api/Patients?search={encodedSearch}" +
                    $"&page={page}&pageSize={pageSize}";

                using var response =
                    await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to load patients.");

                    return View(model);
                }

                var result = await response.Content
                    .ReadFromJsonAsync<PatientPaginationViewModel>();

                if (result != null)
                {
                    model = result;

                    if (model.TotalPages > 0 &&
                        page > model.TotalPages)
                    {
                        return RedirectToAction(
                            nameof(Index),
                            new
                            {
                                search,
                                page = model.TotalPages
                            });
                    }

                    if (model.TotalPages == 0)
                    {
                        model.Page = 1;
                    }
                }
                else
                {
                    TempData["Error"] =
                        "Patient data could not be loaded.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API.";
            }
            catch (JsonException)
            {
                TempData["Error"] =
                    "Could not read patient data.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Please try again.";
            }

            return View(model);
        }

        // POST: Create Patient
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [FromForm] string MRN,
            [FromForm] string Name,
            [FromForm] string Gender,
            [FromForm] string DateOfBirth,
            [FromForm] string? Phone,
            [FromForm] string? Address,
            [FromForm] string? BloodType)
        {
            if (!ValidatePatient(
                MRN,
                Name,
                Gender,
                DateOfBirth,
                Phone,
                Address,
                BloodType,
                out var birthDate))
            {
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var request = new
                {
                    MRN = MRN.Trim().ToUpperInvariant(),
                    Name = Name.Trim(),
                    Gender = Gender.Trim(),

                    DateOfBirth = birthDate.ToDateTime(
                        TimeOnly.MinValue),

                    Phone = Phone?.Trim() ?? string.Empty,
                    Address = Address?.Trim() ?? string.Empty,
                    BloodType = BloodType?.Trim() ?? string.Empty
                };

                using var response = await _httpClient
                    .PostAsJsonAsync(
                        "api/Patients", request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Patient added successfully.";
                }
                else if (
                    response.StatusCode == HttpStatusCode.Conflict)
                {
                    TempData["Error"] =
                        "This Medical Record Number already exists. " +
                        "Please enter a different MRN.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to add patient.");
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

        // POST: Edit Patient
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            [FromForm] int Id,
            [FromForm] string MRN,
            [FromForm] string Name,
            [FromForm] string Gender,
            [FromForm] string DateOfBirth,
            [FromForm] string? Phone,
            [FromForm] string? Address,
            [FromForm] string? BloodType,
            [FromForm] string? search = null,
            [FromForm] int page = 1)
        {
            if (Id <= 0)
            {
                TempData["Error"] =
                    "Invalid patient ID.";

                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            if (!ValidatePatient(
                MRN,
                Name,
                Gender,
                DateOfBirth,
                Phone,
                Address,
                BloodType,
                out var birthDate))
            {
                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            try
            {
                var request = new
                {
                    MRN = MRN.Trim().ToUpperInvariant(),
                    Name = Name.Trim(),
                    Gender = Gender.Trim(),

                    DateOfBirth = birthDate.ToDateTime(
                        TimeOnly.MinValue),

                    Phone = Phone?.Trim() ?? string.Empty,
                    Address = Address?.Trim() ?? string.Empty,
                    BloodType = BloodType?.Trim() ?? string.Empty
                };

                using var response = await _httpClient
                    .PutAsJsonAsync(
                        $"api/Patients/{Id}", request);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Patient updated successfully.";
                }
                else if (
                    response.StatusCode == HttpStatusCode.Conflict)
                {
                    TempData["Error"] =
                        "This Medical Record Number already " +
                        "belongs to another patient.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to update patient.");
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

            return RedirectToAction(
                nameof(Index),
                new { search, page });
        }

        // POST: Delete Patient
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(
            int id,
            [FromForm] string? search = null,
            [FromForm] int page = 1)
        {
            if (id <= 0)
            {
                TempData["Error"] =
                    "Invalid patient ID.";

                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            try
            {
                using var response = await _httpClient
                    .DeleteAsync($"api/Patients/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Patient deleted successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to delete patient.");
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

            return RedirectToAction(
                nameof(Index),
                new { search, page });
        }

        // GET: Patient Appointment History
        [HttpGet]
        public async Task<IActionResult> History(int id)
        {
            if (id <= 0)
            {
                TempData["Error"] =
                    "Invalid patient ID.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response = await _httpClient
                    .GetAsync(
                        $"api/Patients/{id}/appointments");

                if (response.StatusCode ==
                    HttpStatusCode.NotFound)
                {
                    TempData["Error"] =
                        "Patient history was not found.";

                    return RedirectToAction(nameof(Index));
                }

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to load patient history.");

                    return RedirectToAction(nameof(Index));
                }

                var history = await response.Content
                    .ReadFromJsonAsync<PatientHistoryViewModel>();

                if (history == null || history.Patient == null)
                {
                    TempData["Error"] =
                        "Patient history could not be loaded.";

                    return RedirectToAction(nameof(Index));
                }

                return View(history);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API.";
            }
            catch (JsonException)
            {
                TempData["Error"] =
                    "Could not read patient history.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Shared patient validation
        private bool ValidatePatient(
            string? mrn,
            string? name,
            string? gender,
            string? dateOfBirth,
            string? phone,
            string? address,
            string? bloodType,
            out DateOnly birthDate)
        {
            birthDate = default;

            if (string.IsNullOrWhiteSpace(mrn))
            {
                TempData["Error"] =
                    "Medical Record Number (MRN) is required.";

                return false;
            }

            if (mrn.Trim().Length > 30)
            {
                TempData["Error"] =
                    "MRN cannot exceed 30 characters.";

                return false;
            }

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(gender))
            {
                TempData["Error"] =
                    "Patient name and gender are required.";

                return false;
            }

            if (name.Trim().Length > 100)
            {
                TempData["Error"] =
                    "Patient name cannot exceed 100 characters.";

                return false;
            }

            if (gender.Trim().Length > 20)
            {
                TempData["Error"] =
                    "Gender cannot exceed 20 characters.";

                return false;
            }

            if (!DateOnly.TryParseExact(
                dateOfBirth,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out birthDate))
            {
                TempData["Error"] =
                    "Invalid date of birth. Please select a date.";

                return false;
            }

            if (birthDate == DateOnly.MinValue)
            {
                TempData["Error"] =
                    "Invalid date of birth.";

                return false;
            }

            if (birthDate >
                DateOnly.FromDateTime(DateTime.Today))
            {
                TempData["Error"] =
                    "Date of birth cannot be in the future.";

                return false;
            }

            if (phone?.Trim().Length > 20)
            {
                TempData["Error"] =
                    "Phone cannot exceed 20 characters.";

                return false;
            }

            if (address?.Trim().Length > 200)
            {
                TempData["Error"] =
                    "Address cannot exceed 200 characters.";

                return false;
            }

            if (bloodType?.Trim().Length > 100)
            {
                TempData["Error"] =
                    "Blood type cannot exceed 100 characters.";

                return false;
            }

            return true;
        }
    }
}