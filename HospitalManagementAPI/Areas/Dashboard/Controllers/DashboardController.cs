using HospitalManagementAPI.DTOs.Dashboard;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    [Route("api/[area]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(
            IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<ActionResult<DashboardDto>> GetDashboard()
        {
            return Ok(
                await _dashboardService.GetDashboardAsync());
        }
    }
}