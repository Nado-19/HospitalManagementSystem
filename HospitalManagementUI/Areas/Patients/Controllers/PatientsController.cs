using HospitalManagementUI.Areas.Patients.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Areas.Patients.Controllers
{
    [Area("Patients")]
    public class PatientsController : Controller
    {
        private readonly HttpClient _httpClient;

        public PatientsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory
                .CreateClient("HospitalAPI");
        }

        // GET: /Patients/Patients
        // Search and Pagination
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

                var result = await _httpClient
                    .GetFromJsonAsync<PatientPaginationViewModel>(
                        url);

                if (result != null)
                {
                    model = result;

                    // Redirect if the requested page no longer exists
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
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] =
                    "API connection error: " + ex.Message;
            }
            catch (JsonException ex)
            {
                TempData["Error"] =
                    "Data reading error: " + ex.Message;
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
            if (string.IsNullOrWhiteSpace(MRN))
            {
                TempData["Error"] =
                    "Medical Record Number (MRN) is required.";

                return RedirectToAction(nameof(Index));
            }

            MRN = MRN.Trim().ToUpperInvariant();

            if (MRN.Length > 30)
            {
                TempData["Error"] =
                    "MRN cannot exceed 30 characters.";

                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Gender))
            {
                TempData["Error"] =
                    "Patient name and gender are required.";

                return RedirectToAction(nameof(Index));
            }

            if (!DateOnly.TryParseExact(
                DateOfBirth,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var birthDate))
            {
                TempData["Error"] =
                    "Invalid date of birth. Please select a date.";

                return RedirectToAction(nameof(Index));
            }

            if (birthDate > DateOnly.FromDateTime(DateTime.Today))
            {
                TempData["Error"] =
                    "Date of birth cannot be in the future.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                var request = new
                {
                    MRN,
                    Name,
                    Gender,

                    DateOfBirth = birthDate.ToDateTime(
                        TimeOnly.MinValue),

                    Phone = Phone ?? "",
                    Address = Address ?? "",
                    BloodType = BloodType ?? ""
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
                        "This Medical Record Number already exists. Please enter a different MRN.";
                }
                else
                {
                    TempData["Error"] =
                        await GetApiErrorMessage(
                            response,
                            "Failed to add patient.");
                }
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] =
                    "API connection error: " + ex.Message;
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

            if (string.IsNullOrWhiteSpace(MRN))
            {
                TempData["Error"] =
                    "Medical Record Number (MRN) is required.";

                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            MRN = MRN.Trim().ToUpperInvariant();

            if (MRN.Length > 30)
            {
                TempData["Error"] =
                    "MRN cannot exceed 30 characters.";

                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            if (string.IsNullOrWhiteSpace(Name) ||
                string.IsNullOrWhiteSpace(Gender))
            {
                TempData["Error"] =
                    "Patient name and gender are required.";

                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            if (!DateOnly.TryParseExact(
                DateOfBirth,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var birthDate))
            {
                TempData["Error"] =
                    "Invalid date of birth. Please select a date.";

                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            if (birthDate > DateOnly.FromDateTime(DateTime.Today))
            {
                TempData["Error"] =
                    "Date of birth cannot be in the future.";

                return RedirectToAction(
                    nameof(Index),
                    new { search, page });
            }

            try
            {
                var request = new
                {
                    Id,
                    MRN,
                    Name,
                    Gender,

                    DateOfBirth = birthDate.ToDateTime(
                        TimeOnly.MinValue),

                    Phone = Phone ?? "",
                    Address = Address ?? "",
                    BloodType = BloodType ?? ""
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
                        "This Medical Record Number already belongs to another patient.";
                }
                else
                {
                    TempData["Error"] =
                        await GetApiErrorMessage(
                            response,
                            "Failed to update patient.");
                }
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] =
                    "API connection error: " + ex.Message;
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
                        await GetApiErrorMessage(
                            response,
                            "Failed to delete patient.");
                }
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] =
                    "API connection error: " + ex.Message;
            }

            return RedirectToAction(
                nameof(Index),
                new { search, page });
        }

        // ==========================================
        // GET: Patient Appointment History
        // ==========================================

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

                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    TempData["Error"] =
                        "Patient history was not found.";

                    return RedirectToAction(nameof(Index));
                }

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        await GetApiErrorMessage(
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
            catch (HttpRequestException ex)
            {
                TempData["Error"] =
                    "API connection error: " + ex.Message;

                return RedirectToAction(nameof(Index));
            }
            catch (JsonException ex)
            {
                TempData["Error"] =
                    "Data reading error: " + ex.Message;

                return RedirectToAction(nameof(Index));
            }
        }

        // Extract a readable error message from the API
        private static async Task<string> GetApiErrorMessage(
            HttpResponseMessage response,
            string fallbackMessage)
        {
            var content = await response.Content
                .ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                return fallbackMessage;
            }

            try
            {
                using var document =
                    JsonDocument.Parse(content);

                var root = document.RootElement;

                if (root.ValueKind == JsonValueKind.Object)
                {
                    if (root.TryGetProperty(
                        "detail", out var detail) &&
                        detail.ValueKind == JsonValueKind.String)
                    {
                        var message = detail.GetString();

                        if (!string.IsNullOrWhiteSpace(message))
                        {
                            return message;
                        }
                    }

                    if (root.TryGetProperty(
                        "title", out var title) &&
                        title.ValueKind == JsonValueKind.String)
                    {
                        return title.GetString()
                            ?? fallbackMessage;
                    }
                }

                if (root.ValueKind == JsonValueKind.String)
                {
                    return root.GetString()
                        ?? fallbackMessage;
                }
            }
            catch (JsonException)
            {
                if (content.Length <= 300 &&
                    response.Content.Headers.ContentType?.MediaType
                        == "text/plain")
                {
                    return content;
                }
            }

            return fallbackMessage;
        }
    }
}