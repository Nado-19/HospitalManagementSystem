using HospitalManagementAPI.DTOs.Appointments;
using HospitalManagementAPI.DTOs.Common;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<PagedResult<AppointmentDto>> GetAllAsync(
            AppointmentQuery query);

        Task<AppointmentDto?> GetByIdAsync(int id);

        Task<AppointmentDto> CreateAsync(
            CreateAppointmentDto dto);

        Task<AppointmentDto?> UpdateAsync(
            int id, UpdateAppointmentDto dto);

        Task<AppointmentDto?> UpdateStatusAsync(
            int id, UpdateAppointmentStatusDto dto);

        Task<bool> DeleteAsync(int id);
    }
}