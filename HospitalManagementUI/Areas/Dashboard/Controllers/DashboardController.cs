using HospitalManagementUI.Areas.Dashboard.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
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
                var response = await _httpClient.GetAsync(
                    "api/Dashboard");

                if (response.IsSuccessStatusCode)
                {
                    model = await response.Content
                        .ReadFromJsonAsync<DashboardViewModel>()
                        ?? new DashboardViewModel();
                }
                else
                {
                    TempData["Error"] =
                        $"Failed to load dashboard data. " +
                        $"Status: {(int)response.StatusCode}";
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
                    "Could not read dashboard data: " + ex.Message;
            }

            return View(model);
        }
    }
}