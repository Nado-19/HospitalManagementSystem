using HospitalManagementUI.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Net.Http.Json;
using System.Text.Json;

namespace HospitalManagementUI.Controllers
{
    public class AccountController : Controller
    {
        private readonly HttpClient _client;

        public AccountController(IHttpClientFactory factory)
        {
            _client = factory.CreateClient("HospitalAuthAPI");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectByRole();
            }

            return View(new LoginViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                using var response = await _client.PostAsJsonAsync(
                    "api/Auth/login",
                    new
                    {
                        Email = model.Email.Trim(),
                        model.Password
                    });

                if (!response.IsSuccessStatusCode)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Login failed. Check your credentials or try again later.");

                    return View(model);
                }

                var result = await response.Content
                    .ReadFromJsonAsync<LoginResponse>();

                if (result == null ||
                    string.IsNullOrWhiteSpace(result.Token) ||
                    result.ExpiresAt.ToUniversalTime() <= DateTime.UtcNow ||
                    result.Roles == null ||
                    !result.Roles.Any(role =>
                        role == "Admin" ||
                        role == "Receptionist" ||
                        role == "Doctor"))
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Invalid authentication response.");

                    return View(model);
                }

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, result.FullName),
                    new Claim(ClaimTypes.Email, result.Email)
                };

                foreach (var role in result.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                HttpContext.Session.Clear();

                HttpContext.Session.SetString(
                    "AccessToken", result.Token);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal,
                    new AuthenticationProperties
                    {
                        IsPersistent = false,
                        AllowRefresh = false,
                        ExpiresUtc = new DateTimeOffset(
                            result.ExpiresAt.ToUniversalTime())
                    });

                HttpContext.User = principal;

                return RedirectByRole();
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Could not connect to Hospital API.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The request timed out. Please try again.");
            }
            catch (JsonException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Could not read the authentication response.");
            }

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();

            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction(nameof(Login));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            Response.StatusCode = 403;
            return View();
        }

        private IActionResult RedirectByRole()
        {
            if (User.IsInRole("Admin"))
            {
                return RedirectToAction(
                    "Index", "Dashboard",
                    new { area = "Dashboard" });
            }

            if (User.IsInRole("Receptionist"))
            {
                return RedirectToAction(
                    "Index", "Patients",
                    new { area = "Patients" });
            }

            if (User.IsInRole("Doctor"))
            {
                return RedirectToAction(
                    "Index", "DoctorWorkspace",
                    new { area = "" });
            }

            return RedirectToAction(nameof(AccessDenied));
        }
    }
}