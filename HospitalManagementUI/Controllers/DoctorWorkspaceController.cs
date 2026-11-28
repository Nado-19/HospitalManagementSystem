using HospitalManagementUI.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HospitalManagementUI.Controllers
{
    [Authorize(Roles = "Doctor")]
    public class DoctorWorkspaceController : Controller
    {
        private readonly HttpClient _client;

        public DoctorWorkspaceController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("HospitalAPI");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ViewBag.Appointments = Array.Empty<JsonElement>();
            ViewBag.Prescriptions = Array.Empty<JsonElement>();

            try
            {
                using var appointmentsResponse =
                    await _client.GetAsync(
                        "api/doctor-workspace/appointments");

                if (!appointmentsResponse.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            appointmentsResponse,
                            "Could not load appointments.");

                    return View();
                }

                using var prescriptionsResponse =
                    await _client.GetAsync(
                        "api/doctor-workspace/prescriptions");

                if (!prescriptionsResponse.IsSuccessStatusCode)
                {
                    TempData["Error"] =
                        await ApiErrorHelper.GetErrorMessageAsync(
                            prescriptionsResponse,
                            "Could not load prescriptions.");

                    return View();
                }

                ViewBag.Appointments =
                    await ReadItemsAsync(appointmentsResponse);

                ViewBag.Prescriptions =
                    await ReadItemsAsync(prescriptionsResponse);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to Hospital API.";
            }
            catch (TaskCanceledException)
            {
                TempData["Error"] =
                    "The request timed out. Please try again.";
            }
            catch (JsonException)
            {
                TempData["Error"] =
                    "Could not read workspace data.";
            }

            return View();
        }

        private static async Task<JsonElement[]> ReadItemsAsync(
            HttpResponseMessage response)
        {
            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStringAsync());

            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new JsonException("Expected a JSON array.");
            }

            return document.RootElement
                .EnumerateArray()
                .Select(item => item.Clone())
                .ToArray();
        }
    }
}