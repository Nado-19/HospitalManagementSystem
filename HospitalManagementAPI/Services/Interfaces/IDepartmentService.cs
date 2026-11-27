using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Departments;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task<PagedResult<DepartmentDto>> GetAllAsync(
            PaginationQuery query);

        Task<DepartmentDto?> GetByIdAsync(int id);

        Task<DepartmentDto> CreateAsync(
            CreateDepartmentDto dto);

        Task<DepartmentDto?> UpdateAsync(
            int id, UpdateDepartmentDto dto);

        Task<bool> DeleteAsync(int id);
    }
}