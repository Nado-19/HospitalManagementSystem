using HospitalManagementAPI.Areas.Doctors.Models;
using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Departments;
using HospitalManagementAPI.DTOs.Doctors;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Globalization;

namespace HospitalManagementAPI.Services.Implementations
{
    public class DoctorService : IDoctorService
    {
        private readonly ApplicationDbContext _context;

        public DoctorService(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL - Filtering, Search, Pagination and Sorting
        public async Task<PagedResult<DoctorDto>> GetAllAsync(
            DoctorQuery query)
        {
            var doctors = _context.Doctors
                .AsNoTracking()
                .Where(d => !d.IsDeleted);

            // Filter by department
            if (query.DepartmentId.HasValue)
            {
                doctors = doctors.Where(d =>
                    d.DepartmentId == query.DepartmentId.Value);
            }

            // Filter by specialty
            if (!string.IsNullOrWhiteSpace(query.Specialty))
            {
                var specialty = query.Specialty.Trim();

                doctors = doctors.Where(d =>
                    d.Specialization == specialty);
            }

            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                doctors = doctors.Where(d =>
                    d.Name.Contains(search) ||
                    d.Specialization.Contains(search) ||
                    d.Phone.Contains(search) ||
                    d.Email.Contains(search));
            }

            // Sorting
            doctors = query.SortBy?.Trim().ToLowerInvariant() switch
            {
                "specialty" or "specialization" =>
                    query.Descending
                        ? doctors.OrderByDescending(d => d.Specialization)
                            .ThenBy(d => d.Id)
                        : doctors.OrderBy(d => d.Specialization)
                            .ThenBy(d => d.Id),

                "department" =>
                    query.Descending
                        ? doctors.OrderByDescending(d => d.Department!.Name)
                            .ThenBy(d => d.Id)
                        : doctors.OrderBy(d => d.Department!.Name)
                            .ThenBy(d => d.Id),

                "createdat" =>
                    query.Descending
                        ? doctors.OrderByDescending(d => d.CreatedAt)
                            .ThenBy(d => d.Id)
                        : doctors.OrderBy(d => d.CreatedAt)
                            .ThenBy(d => d.Id),

                "id" =>
                    query.Descending
                        ? doctors.OrderByDescending(d => d.Id)
                        : doctors.OrderBy(d => d.Id),

                _ => query.Descending
                    ? doctors.OrderByDescending(d => d.Name)
                        .ThenBy(d => d.Id)
                    : doctors.OrderBy(d => d.Name)
                        .ThenBy(d => d.Id)
            };

            // Count before pagination
            var totalCount = await doctors.CountAsync();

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

                doctors = skip >= totalCount
                    ? doctors.Take(0)
                    : doctors.Skip((int)skip).Take(pageSize);
            }

            var items = await doctors
                .Select(DoctorProjection)
                .ToListAsync();

            return new PagedResult<DoctorDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Search = query.Search
            };
        }

        // GET BY ID
        public async Task<DoctorDto?> GetByIdAsync(int id)
        {
            return await _context.Doctors
                .AsNoTracking()
                .Where(d => d.Id == id && !d.IsDeleted)
                .Select(DoctorProjection)
                .FirstOrDefaultAsync();
        }

        // CREATE
        public async Task<DoctorDto> CreateAsync(
            CreateDoctorDto dto)
        {
            await ValidateDepartmentAsync(dto.DepartmentId);

            var doctor = new Doctor
            {
                Name = dto.Name.Trim(),
                Specialization = dto.Specialization.Trim(),
                Phone = dto.Phone?.Trim() ?? string.Empty,
                Email = dto.Email?.Trim() ?? string.Empty,
                DepartmentId = dto.DepartmentId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                IsDeleted = false
            };

            _context.Doctors.Add(doctor);

            await _context.SaveChangesAsync();

            return (await GetByIdAsync(doctor.Id))!;
        }

        // UPDATE
        public async Task<DoctorDto?> UpdateAsync(
            int id, UpdateDoctorDto dto)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d =>
                    d.Id == id && !d.IsDeleted);

            if (doctor == null)
            {
                return null;
            }

            await ValidateDepartmentAsync(dto.DepartmentId);

            doctor.Name = dto.Name.Trim();

            doctor.Specialization =
                dto.Specialization.Trim();

            doctor.Phone =
                dto.Phone?.Trim() ?? string.Empty;

            doctor.Email =
                dto.Email?.Trim() ?? string.Empty;

            doctor.DepartmentId = dto.DepartmentId;

            doctor.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // HARD DELETE - All Environments
        public async Task<bool> DeleteAsync(int id)
        {
            var doctor = await _context.Doctors
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

            if (doctor == null)
            {
                return false;
            }

            // Prevent deleting doctors with related appointments
            var hasAppointments = await _context.Appointments
                .AnyAsync(a => a.DoctorId == id && !a.IsDeleted);

            if (hasAppointments)
            {
                throw new InvalidOperationException(
                    "Cannot delete a doctor with related appointments.");
            }

            doctor.IsDeleted = true;
            doctor.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        // GET AVAILABLE SLOTS
        public async Task<DoctorSlotsDto?> GetAvailableSlotsAsync(
            int id, DateOnly date)
        {
            var doctorExists = await _context.Doctors
                .AnyAsync(d =>
                    d.Id == id && !d.IsDeleted);

            if (!doctorExists)
            {
                return null;
            }

            var result = new DoctorSlotsDto
            {
                DoctorId = id,
                Date = date
            };

            // Working days: Sunday to Thursday
            if (date.DayOfWeek == DayOfWeek.Friday ||
                date.DayOfWeek == DayOfWeek.Saturday)
            {
                result.Message =
                    "The doctor is not available on weekends.";

                return result;
            }

            // Prevent past dates
            if (date < DateOnly.FromDateTime(DateTime.Now))
            {
                result.Message =
                    "Appointments cannot be booked in the past.";

                return result;
            }

            var dayStart = date.ToDateTime(TimeOnly.MinValue);

            var dayEnd = dayStart.AddDays(1);

            // Get occupied appointments
            var bookedAppointments = await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    a.DoctorId == id &&
                    !a.IsDeleted &&
                    a.AppointmentDate >= dayStart &&
                    a.AppointmentDate < dayEnd &&
                    (
                        a.Status == "Booked" ||
                        a.Status == "Scheduled" ||
                        a.Status == "CheckedIn" ||
                        a.Status == "Completed"
                    ))
                .Select(a => a.AppointmentDate)
                .ToListAsync();

            // Working hours: 08:00 AM - 03:00 PM
            var startTime = dayStart.AddHours(8);

            var endTime = dayStart.AddHours(15);

            var now = DateTime.Now;

            // Generate 30-minute slots
            for (var slot = startTime;
                 slot < endTime;
                 slot = slot.AddMinutes(30))
            {
                // Skip past slots
                if (slot <= now)
                {
                    continue;
                }

                var slotEnd = slot.AddMinutes(30);

                // Prevent overlapping appointments
                var isBooked = bookedAppointments.Any(
                    appointment =>
                        appointment < slotEnd &&
                        appointment.AddMinutes(30) > slot);

                if (!isBooked)
                {
                    result.AvailableSlots.Add(
                        slot.ToString(
                            "HH:mm",
                            CultureInfo.InvariantCulture));
                }
            }

            result.IsFullyBooked =
                result.AvailableSlots.Count == 0;

            result.Message = result.IsFullyBooked
                ? "No available slots for the selected date."
                : "Available slots retrieved successfully.";

            return result;
        }

        // Validate department
        private async Task ValidateDepartmentAsync(
            int departmentId)
        {
            var departmentExists =
                await _context.Departments.AnyAsync(d =>
                    d.Id == departmentId &&
                    !d.IsDeleted);

            if (!departmentExists)
            {
                throw new ArgumentException(
                    "The selected department does not exist.");
            }
        }

        // Entity to DTO Projection
        private static readonly
            Expression<Func<Doctor, DoctorDto>> DoctorProjection =
                doctor => new DoctorDto
                {
                    Id = doctor.Id,
                    Name = doctor.Name,
                    Specialization = doctor.Specialization,
                    Phone = doctor.Phone,
                    Email = doctor.Email,
                    DepartmentId = doctor.DepartmentId,
                    CreatedAt = doctor.CreatedAt,
                    UpdatedAt = doctor.UpdatedAt,

                    Department = doctor.Department == null
                        ? null
                        : new DepartmentDto
                        {
                            Id = doctor.Department.Id,
                            Name = doctor.Department.Name,
                            Location = doctor.Department.Location,
                            CreatedAt = doctor.Department.CreatedAt,
                            UpdatedAt = doctor.Department.UpdatedAt
                        }
                };
    }
}