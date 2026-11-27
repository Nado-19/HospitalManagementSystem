using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Patients;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IPatientService
    {
        Task<PagedResult<PatientDto>> GetAllAsync(
            PaginationQuery query);

        Task<PatientDto?> GetByIdAsync(int id);

        Task<PatientDto> CreateAsync(
            CreatePatientDto dto);

        Task<PatientDto?> UpdateAsync(
            int id, UpdatePatientDto dto);

        Task<bool> DeleteAsync(int id);

        Task<PatientAppointmentHistoryDto?>
            GetAppointmentHistoryAsync(int id);
    }
}