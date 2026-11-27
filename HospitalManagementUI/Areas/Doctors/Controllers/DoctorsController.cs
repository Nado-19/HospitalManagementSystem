using HospitalManagementUI.Areas.Departments.Models;
using HospitalManagementUI.Areas.Doctors.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;

namespace HospitalManagementUI.Areas.Doctors.Controllers
{
    [Area("Doctors")]
    public class DoctorsController : Controller
    {
        private readonly HttpClient _httpClient;

        public DoctorsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("HospitalAPI");
        }

        // عرض صفحة الأطباء
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var doctors = new List<Doctor>();
            var departments = new List<Department>();

            try
            {
                doctors = await _httpClient.GetFromJsonAsync<List<Doctor>>(
                    "api/Doctors") ?? new List<Doctor>();

                departments = await _httpClient.GetFromJsonAsync<List<Department>>(
                    "api/Departments") ?? new List<Department>();
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Could not connect to the API. Make sure it is running.";
            }
            catch (System.Text.Json.JsonException)
            {
                TempData["Error"] =
                    "Could not read data from the API.";
            }

            ViewBag.Departments = departments;

            return View(doctors);
        }

        // إضافة طبيب
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Doctors", doctor);

            TempData[response.IsSuccessStatusCode ? "Success" : "Error"] =
                response.IsSuccessStatusCode
                    ? "Doctor added successfully."
                    : "Failed to add doctor.";

            return RedirectToAction(nameof(Index));
        }

        // تعديل طبيب
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Doctor doctor)
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/Doctors/{doctor.Id}", doctor);

            TempData[response.IsSuccessStatusCode ? "Success" : "Error"] =
                response.IsSuccessStatusCode
                    ? "Doctor updated successfully."
                    : "Failed to update doctor.";

            return RedirectToAction(nameof(Index));
        }

        // حذف طبيب (Soft Delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync(
                $"api/Doctors/{id}");

            TempData[response.IsSuccessStatusCode ? "Success" : "Error"] =
                response.IsSuccessStatusCode
                    ? "Doctor deleted successfully."
                    : "Failed to delete doctor.";

            return RedirectToAction(nameof(Index));
        }
    }
}