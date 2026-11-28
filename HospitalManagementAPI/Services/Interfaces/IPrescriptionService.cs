using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Prescriptions;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IPrescriptionService
    {
        Task<PagedResult<PrescriptionDto>> GetAllAsync(
            PrescriptionQuery query);

        Task<PrescriptionDto?> GetByIdAsync(int id);

        Task<PrescriptionDto> CreateAsync(
            CreatePrescriptionDto dto);

        Task<PrescriptionDto?> UpdateAsync(
            int id,
            UpdatePrescriptionDto dto);

        Task<bool> DeleteAsync(int id);
    }
}