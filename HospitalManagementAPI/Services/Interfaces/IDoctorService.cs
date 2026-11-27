using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Doctors;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<PagedResult<DoctorDto>> GetAllAsync(
            DoctorQuery query);

        Task<DoctorDto?> GetByIdAsync(int id);

        Task<DoctorDto> CreateAsync(
            CreateDoctorDto dto);

        Task<DoctorDto?> UpdateAsync(
            int id, UpdateDoctorDto dto);

        Task<bool> DeleteAsync(int id);

        Task<DoctorSlotsDto?> GetAvailableSlotsAsync(
            int id, DateOnly date);
    }
}