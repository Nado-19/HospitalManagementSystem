using HospitalManagementUI.Areas.Departments.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace HospitalManagementUI.Areas.Departments.Controllers
{
    [Area("Departments")]
    public class DepartmentsController : Controller
    {
        private readonly HttpClient _client;

        public DepartmentsController(
            IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory
                .CreateClient("HospitalAPI");
        }

        // GET: Display departments
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var departments = await _client
                    .GetFromJsonAsync<List<Department>>(
                        "api/Departments");

                return View(
                    departments ?? new List<Department>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error = "Unable to connect to the API.";

                return View(new List<Department>());
            }
        }

        // POST: Add department
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            string name, string location)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Department name is required.";
                return RedirectToAction(nameof(Index));
            }

            var department = new
            {
                Name = name,
                Location = location ?? string.Empty
            };

            try
            {
                var response = await _client.PostAsJsonAsync(
                    "api/Departments", department);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Department added successfully.";
                }
                else
                {
                    TempData["Error"] =
                        "Unable to add department.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to the API.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Edit department
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, string name, string location)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                TempData["Error"] = "Department name is required.";
                return RedirectToAction(nameof(Index));
            }

            var department = new
            {
                Name = name,
                Location = location ?? string.Empty
            };

            try
            {
                var response = await _client.PutAsJsonAsync(
                    $"api/Departments/{id}", department);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Department updated successfully.";
                }
                else
                {
                    TempData["Error"] =
                        "Unable to update department.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to the API.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Delete department
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync(
                    $"api/Departments/{id}");

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] =
                        "Department deleted successfully.";
                }
                else
                {
                    TempData["Error"] =
                        "Unable to delete department.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to the API.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}