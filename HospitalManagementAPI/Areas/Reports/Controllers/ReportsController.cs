using Microsoft.AspNetCore.Authorization;
using HospitalManagementAPI.DTOs.Reports;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementAPI.Areas.Reports.Controllers
{
    [Area("Reports")]
    [Route("api/[area]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("daily-summary")]
        public async Task<ActionResult<DailySummaryDto>>
            GetDailySummary([FromQuery] DateOnly? date)
        {
            var selectedDate = date ??
                DateOnly.FromDateTime(DateTime.Today);

            if (selectedDate == DateOnly.MinValue ||
                selectedDate == DateOnly.MaxValue)
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid date",
                    detail: "Please provide a valid report date.");
            }

            var report = await _reportService
                .GetDailySummaryAsync(selectedDate);

            return Ok(report);
        }
    }
}