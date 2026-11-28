using HospitalManagementAPI.DTOs.Reports;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IReportService
    {
        Task<DailySummaryDto> GetDailySummaryAsync(
            DateOnly date);
    }
}