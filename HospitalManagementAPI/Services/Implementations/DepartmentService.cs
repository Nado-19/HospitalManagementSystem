using HospitalManagementAPI.Areas.Departments.Models;
using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Departments;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Services.Implementations
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL - Search, Pagination and Sorting
        public async Task<PagedResult<DepartmentDto>> GetAllAsync(
            PaginationQuery query)
        {
            var departments = _context.Departments
                .AsNoTracking()
                .Where(d => !d.IsDeleted);

            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                departments = departments.Where(d =>
                    d.Name.Contains(search) ||
                    d.Location.Contains(search));
            }

            // Sorting
            departments = query.SortBy?.Trim().ToLowerInvariant() switch
            {
                "name" => query.Descending
                    ? departments.OrderByDescending(d => d.Name)
                        .ThenBy(d => d.Id)
                    : departments.OrderBy(d => d.Name)
                        .ThenBy(d => d.Id),

                "location" => query.Descending
                    ? departments.OrderByDescending(d => d.Location)
                        .ThenBy(d => d.Id)
                    : departments.OrderBy(d => d.Location)
                        .ThenBy(d => d.Id),

                "createdat" => query.Descending
                    ? departments.OrderByDescending(d => d.CreatedAt)
                        .ThenBy(d => d.Id)
                    : departments.OrderBy(d => d.CreatedAt)
                        .ThenBy(d => d.Id),

                _ => query.Descending
                    ? departments.OrderByDescending(d => d.Id)
                    : departments.OrderBy(d => d.Id)
            };

            // Total records before pagination
            var totalCount = await departments.CountAsync();

            var usePagination =
                query.Page.HasValue ||
                query.PageSize.HasValue;

            var page = query.Page ?? 1;

            var pageSize = query.PageSize ??
                (usePagination ? 10 : Math.Max(totalCount, 1));

            // Pagination
            if (usePagination)
            {
                var skip = (long)(page - 1) * pageSize;

                departments = skip >= totalCount
                    ? departments.Take(0)
                    : departments.Skip((int)skip).Take(pageSize);
            }

            // Convert entities to DTOs
            var items = await departments
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Location = d.Location,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                })
                .ToListAsync();

            return new PagedResult<DepartmentDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Search = query.Search
            };
        }

        // GET BY ID
        public async Task<DepartmentDto?> GetByIdAsync(int id)
        {
            return await _context.Departments
                .AsNoTracking()
                .Where(d => d.Id == id && !d.IsDeleted)
                .Select(d => new DepartmentDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Location = d.Location,
                    CreatedAt = d.CreatedAt,
                    UpdatedAt = d.UpdatedAt
                })
                .FirstOrDefaultAsync();
        }

        // CREATE
        public async Task<DepartmentDto> CreateAsync(
            CreateDepartmentDto dto)
        {
            var department = new Department
            {
                Name = dto.Name.Trim(),
                Location = dto.Location?.Trim() ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                IsDeleted = false
            };

            _context.Departments.Add(department);

            await _context.SaveChangesAsync();

            return MapToDto(department);
        }

        // UPDATE
        public async Task<DepartmentDto?> UpdateAsync(
            int id, UpdateDepartmentDto dto)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d =>
                    d.Id == id && !d.IsDeleted);

            if (department == null)
            {
                return null;
            }

            department.Name = dto.Name.Trim();

            department.Location =
                dto.Location?.Trim() ?? string.Empty;

            department.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return MapToDto(department);
        }

        // HARD DELETE - All Environments
        public async Task<bool> DeleteAsync(int id)
        {
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

            if (department == null)
            {
                return false;
            }

            // Prevent deleting departments with related doctors
            var hasDoctors = await _context.Doctors
                .AnyAsync(d => d.DepartmentId == id && !d.IsDeleted);

            if (hasDoctors)
            {
                throw new InvalidOperationException(
                    "Cannot delete a department with related doctors.");
            }

            department.IsDeleted = true;
            department.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        // Entity to DTO Mapping
        private static DepartmentDto MapToDto(
            Department department)
        {
            return new DepartmentDto
            {
                Id = department.Id,
                Name = department.Name,
                Location = department.Location,
                CreatedAt = department.CreatedAt,
                UpdatedAt = department.UpdatedAt
            };
        }
    }
}