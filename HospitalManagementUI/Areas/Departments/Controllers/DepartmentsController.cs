using Microsoft.AspNetCore.Authorization;
using HospitalManagementUI.Areas.Departments.Models;
using HospitalManagementUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Areas.Departments.Controllers
{
    [Area("Departments")]
    [Authorize(Roles = "Admin,Receptionist")]
    public class DepartmentsController : Controller
    {
        private readonly HttpClient _client;

        public DepartmentsController(
            IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory
                .CreateClient("HospitalAPI");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                using var response = await _client
                    .GetAsync("api/Departments");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.Error =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to load departments.");

                    return View(new List<Department>());
                }

                var departments = await response.Content
                    .ReadFromJsonAsync<List<Department>>();

                if (departments == null)
                {
                    ViewBag.Error =
                        "Department data could not be loaded.";
                }

                return View(
                    departments ?? new List<Department>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error =
                    "Unable to connect to Hospital API.";
            }
            catch (JsonException)
            {
                ViewBag.Error =
                    "Could not read department data.";
            }
            catch (TaskCanceledException)
            {
                ViewBag.Error =
                    "The request timed out. Please try again.";
            }

            return View(new List<Department>());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string name,
            string? location)
        {
            if (!ValidateDepartment(name, location))
            {
                return RedirectToAction(nameof(Index));
            }

            var department = new
            {
                Name = name.Trim(),
                Location = location?.Trim() ?? string.Empty
            };

            try
            {
                using var response = await _client
                    .PostAsJsonAsync(
                        "api/Departments", department);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Department added successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Unable to add department.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to connect to Hospital API.";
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
        public async Task<IActionResult> Edit(
            int id,
            string name,
            string? location)
        {
            if (id <= 0)
            {
                TempData["Error"] =
                    "Invalid department ID.";

                return RedirectToAction(nameof(Index));
            }

            if (!ValidateDepartment(name, location))
            {
                return RedirectToAction(nameof(Index));
            }

            var department = new
            {
                Name = name.Trim(),
                Location = location?.Trim() ?? string.Empty
            };

            try
            {
                using var response = await _client
                    .PutAsJsonAsync(
                        $"api/Departments/{id}", department);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Department updated successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Unable to update department.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to connect to Hospital API.";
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
                    "Invalid department ID.";

                return RedirectToAction(nameof(Index));
            }

            try
            {
                using var response = await _client
                    .DeleteAsync($"api/Departments/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Department deleted successfully.";
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Unable to delete department.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to connect to Hospital API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Reload the page " +
                    "before trying again.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ValidateDepartment(
            string? name,
            string? location)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] =
                    "Department name is required.";

                return false;
            }

            if (name.Trim().Length > 100)
            {
                TempData["Error"] =
                    "Department name cannot exceed 100 characters.";

                return false;
            }

            if (location?.Trim().Length > 200)
            {
                TempData["Error"] =
                    "Location cannot exceed 200 characters.";

                return false;
            }

            return true;
        }
    }
}