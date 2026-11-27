using HospitalManagementAPI.DTOs.Dashboard;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardAsync();
    }
}