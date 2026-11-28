using Microsoft.AspNetCore.Authorization;
using HospitalManagementUI.Areas.Dashboard.Models;
using HospitalManagementUI.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly HttpClient _httpClient;

        public DashboardController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory
                .CreateClient("HospitalAPI");
        }

        // GET: /Dashboard/Dashboard
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();

            try
            {
                using var response = await _httpClient
                    .GetAsync("api/Dashboard");

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content
                        .ReadFromJsonAsync<DashboardViewModel>();

                    if (result != null)
                    {
                        model = result;
                    }
                    else
                    {
                        TempData["Error"] =
                            "Dashboard data could not be loaded.";
                    }
                }
                else
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            response,
                            "Failed to load dashboard data.");
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API. " +
                    "Please make sure the API is running.";
            }
            catch (JsonException)
            {
                TempData["Error"] =
                    "Could not read dashboard data.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Please try again.";
            }

            return View(model);
        }
    }
}