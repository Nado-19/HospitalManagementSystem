using HospitalManagementAPI.Areas.Appointments.Models;
using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Appointments;
using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Doctors;
using HospitalManagementAPI.DTOs.Patients;
using HospitalManagementAPI.DTOs.Departments;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Linq.Expressions;
using System.Data;

namespace HospitalManagementAPI.Services.Implementations
{
    public class AppointmentService : IAppointmentService
    {
        private readonly ApplicationDbContext _context;

        private const int SlotMinutes = 30;
        private const int StartHour = 8;
        private const int EndHour = 15;

        public AppointmentService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL - Filtering, Search, Sorting and Pagination
        public async Task<PagedResult<AppointmentDto>> GetAllAsync(
            AppointmentQuery query)
        {
            var appointments = _context.Appointments
                .AsNoTracking()
                .Where(a => !a.IsDeleted);

            // Filter by Doctor
            if (query.DoctorId.HasValue)
            {
                appointments = appointments.Where(a =>
                    a.DoctorId == query.DoctorId.Value);
            }

            // Filter by Patient
            if (query.PatientId.HasValue)
            {
                appointments = appointments.Where(a =>
                    a.PatientId == query.PatientId.Value);
            }

            // Filter by Date
            if (query.Date.HasValue)
            {
                if (query.Date.Value == DateOnly.MaxValue)
                {
                    throw new ArgumentException(
                        "Invalid appointment date.");
                }

                var dayStart = query.Date.Value
                    .ToDateTime(TimeOnly.MinValue);

                var dayEnd = dayStart.AddDays(1);

                appointments = appointments.Where(a =>
                    a.AppointmentDate >= dayStart &&
                    a.AppointmentDate < dayEnd);
            }

            // Filter by Status
            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var status = NormalizeStatus(query.Status);

                if (status == "Booked")
                {
                    appointments = appointments.Where(a =>
                        a.Status == "Booked" ||
                        a.Status == "Scheduled");
                }
                else
                {
                    appointments = appointments.Where(a =>
                        a.Status == status);
                }
            }

            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                appointments = appointments.Where(a =>
                    (a.Patient != null &&
                     (a.Patient.Name.Contains(search) ||
                      a.Patient.MRN.Contains(search))) ||

                    (a.Doctor != null &&
                     a.Doctor.Name.Contains(search)) ||

                    a.Status.Contains(search) ||
                    a.Notes.Contains(search));
            }

            // Sorting
            appointments =
                query.SortBy?.Trim().ToLowerInvariant() switch
                {
                    "doctor" => query.Descending
                        ? appointments
                            .OrderByDescending(a => a.Doctor!.Name)
                            .ThenBy(a => a.Id)
                        : appointments
                            .OrderBy(a => a.Doctor!.Name)
                            .ThenBy(a => a.Id),

                    "patient" => query.Descending
                        ? appointments
                            .OrderByDescending(a => a.Patient!.Name)
                            .ThenBy(a => a.Id)
                        : appointments
                            .OrderBy(a => a.Patient!.Name)
                            .ThenBy(a => a.Id),

                    "status" => query.Descending
                        ? appointments
                            .OrderByDescending(a => a.Status)
                            .ThenBy(a => a.Id)
                        : appointments
                            .OrderBy(a => a.Status)
                            .ThenBy(a => a.Id),

                    "id" => query.Descending
                        ? appointments.OrderByDescending(a => a.Id)
                        : appointments.OrderBy(a => a.Id),

                    "createdat" => query.Descending
                        ? appointments
                            .OrderByDescending(a => a.CreatedAt)
                            .ThenBy(a => a.Id)
                        : appointments
                            .OrderBy(a => a.CreatedAt)
                            .ThenBy(a => a.Id),

                    "date" or "appointmentdate" =>
                        query.Descending
                            ? appointments
                                .OrderByDescending(a => a.AppointmentDate)
                                .ThenByDescending(a => a.Id)
                            : appointments
                                .OrderBy(a => a.AppointmentDate)
                                .ThenBy(a => a.Id),

                    _ => appointments
                        .OrderByDescending(a => a.AppointmentDate)
                        .ThenByDescending(a => a.Id)
                };

            var totalCount = await appointments.CountAsync();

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

                appointments = skip >= totalCount
                    ? appointments.Take(0)
                    : appointments
                        .Skip((int)skip)
                        .Take(pageSize);
            }

            var items = await appointments
                .Select(AppointmentProjection)
                .ToListAsync();

            return new PagedResult<AppointmentDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Search = query.Search
            };
        }

        // GET BY ID
        public async Task<AppointmentDto?> GetByIdAsync(int id)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.Id == id && !a.IsDeleted)
                .Select(AppointmentProjection)
                .FirstOrDefaultAsync();
        }

        // CREATE APPOINTMENT
        public async Task<AppointmentDto> CreateAsync(
            CreateAppointmentDto dto)
        {
            var status = NormalizeStatus(dto.Status);

            if (status != "Booked")
            {
                throw new ArgumentException(
                    "New appointments must have Booked status.");
            }

            try
            {
                // Prevent concurrent double booking
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                await ValidateBookingAsync(
                    dto.PatientId,
                    dto.DoctorId,
                    dto.AppointmentDate);

                var appointment = new Appointment
                {
                    PatientId = dto.PatientId,
                    DoctorId = dto.DoctorId,
                    AppointmentDate = dto.AppointmentDate,
                    Status = "Booked",
                    Notes = dto.Notes?.Trim() ?? string.Empty,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = null,
                    IsDeleted = false
                };

                _context.Appointments.Add(appointment);

                await _context.SaveChangesAsync();

                var result = await GetByIdAsync(appointment.Id);

                await transaction.CommitAsync();

                return result!;
            }
            catch (Exception ex) when (IsBookingConflict(ex))
            {
                throw new InvalidOperationException(
                    "A concurrent booking conflict occurred. Please try another slot or retry.",
                    ex);
            }
        }

        // UPDATE APPOINTMENT
        public async Task<AppointmentDto?> UpdateAsync(
            int id, UpdateAppointmentDto dto)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a =>
                        a.Id == id && !a.IsDeleted);

                if (appointment == null)
                {
                    return null;
                }

                var currentStatus =
                    NormalizeStatus(appointment.Status);

                var newStatus =
                    NormalizeStatus(dto.Status);

                ValidateStatusTransition(
                    currentStatus, newStatus);

                var bookingChanged =
                    appointment.PatientId != dto.PatientId ||
                    appointment.DoctorId != dto.DoctorId ||
                    appointment.AppointmentDate !=
                        dto.AppointmentDate;

                // Only booked appointments can be rescheduled
                if (bookingChanged)
                {
                    if (currentStatus != "Booked" ||
                        newStatus != "Booked")
                    {
                        throw new ArgumentException(
                            "Only booked appointments can be rescheduled.");
                    }

                    await ValidateBookingAsync(
                        dto.PatientId,
                        dto.DoctorId,
                        dto.AppointmentDate,
                        id);
                }

                appointment.PatientId = dto.PatientId;

                appointment.DoctorId = dto.DoctorId;

                appointment.AppointmentDate =
                    dto.AppointmentDate;

                appointment.Status = newStatus;

                appointment.Notes =
                    dto.Notes?.Trim() ?? string.Empty;

                appointment.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var result = await GetByIdAsync(id);

                await transaction.CommitAsync();

                return result;
            }
            catch (Exception ex) when (IsBookingConflict(ex))
            {
                throw new InvalidOperationException(
                    "A concurrent booking conflict occurred. Please retry.",
                    ex);
            }
        }

        // PATCH - UPDATE STATUS ONLY
        public async Task<AppointmentDto?> UpdateStatusAsync(
            int id, UpdateAppointmentStatusDto dto)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var appointment = await _context.Appointments
                    .FirstOrDefaultAsync(a =>
                        a.Id == id && !a.IsDeleted);

                if (appointment == null)
                {
                    return null;
                }

                var currentStatus =
                    NormalizeStatus(appointment.Status);

                var newStatus =
                    NormalizeStatus(dto.Status);

                ValidateStatusTransition(
                    currentStatus, newStatus);

                appointment.Status = newStatus;

                appointment.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                var result = await GetByIdAsync(id);

                await transaction.CommitAsync();

                return result;
            }
            catch (Exception ex) when (IsBookingConflict(ex))
            {
                throw new InvalidOperationException(
                    "The appointment was modified concurrently. Please retry.",
                    ex);
            }
        }

        // HARD DELETE - Temporary during development
        public async Task<bool> DeleteAsync(int id)
        {
            var appointment = await _context.Appointments
                .FirstOrDefaultAsync(a => a.Id == id && !a.IsDeleted);

            if (appointment == null)
            {
                return false;
            }

            if (await _context.Prescriptions.AnyAsync(p => p.AppointmentId == id && !p.IsDeleted)) { throw new InvalidOperationException("Cannot delete an appointment with related prescriptions."); }
            appointment.IsDeleted = true;
            appointment.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        // BOOKING VALIDATION
        private async Task ValidateBookingAsync(
            int patientId,
            int doctorId,
            DateTime appointmentDate,
            int? appointmentId = null)
        {
            // Validate Patient
            var patientExists = await _context.Patients
                .AnyAsync(p =>
                    p.Id == patientId &&
                    !p.IsDeleted);

            if (!patientExists)
            {
                throw new ArgumentException(
                    "The selected patient does not exist.");
            }

            // Validate Doctor
            var doctorExists = await _context.Doctors
                .AnyAsync(d =>
                    d.Id == doctorId &&
                    !d.IsDeleted);

            if (!doctorExists)
            {
                throw new ArgumentException(
                    "The selected doctor does not exist.");
            }

            // Validate Appointment Date
            if (appointmentDate == default)
            {
                throw new ArgumentException(
                    "Appointment date is required.");
            }

            // Prevent past appointments
            if (appointmentDate <= DateTime.Now)
            {
                throw new ArgumentException(
                    "Appointments cannot be booked in the past.");
            }

            // Working days: Sunday to Thursday
            if (appointmentDate.DayOfWeek == DayOfWeek.Friday ||
                appointmentDate.DayOfWeek == DayOfWeek.Saturday)
            {
                throw new ArgumentException(
                    "Appointments are available from Sunday to Thursday.");
            }

            var workingStart =
                appointmentDate.Date.AddHours(StartHour);

            var workingEnd =
                appointmentDate.Date.AddHours(EndHour);

            // Working Hours
            if (appointmentDate < workingStart ||
                appointmentDate >= workingEnd)
            {
                throw new ArgumentException(
                    "Appointments must be between 08:00 and 15:00.");
            }

            // Validate 30-minute slots
            if (appointmentDate.Minute % SlotMinutes != 0 ||
                appointmentDate.Ticks % TimeSpan.TicksPerMinute != 0)
            {
                throw new ArgumentException(
                    "Appointments must start at a 30-minute slot.");
            }

            var appointmentEnd =
                appointmentDate.AddMinutes(SlotMinutes);

            if (appointmentEnd > workingEnd)
            {
                throw new ArgumentException(
                    "The appointment exceeds working hours.");
            }

            var overlapStart =
                appointmentDate.AddMinutes(-SlotMinutes);

            // Prevent Double Booking
            var hasConflict = await _context.Appointments
                .AnyAsync(a =>
                    a.DoctorId == doctorId &&
                    !a.IsDeleted &&

                    (!appointmentId.HasValue ||
                     a.Id != appointmentId.Value) &&

                    (
                        a.Status == "Booked" ||
                        a.Status == "Scheduled" ||
                        a.Status == "CheckedIn" ||
                        a.Status == "Completed"
                    ) &&

                    a.AppointmentDate < appointmentEnd &&
                    a.AppointmentDate > overlapStart);

            if (hasConflict)
            {
                throw new InvalidOperationException(
                    "The doctor already has an appointment at this time.");
            }
        }

        // NORMALIZE AND VALIDATE STATUS
        private static string NormalizeStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new ArgumentException(
                    "Appointment status is required.");
            }

            var value = status.Trim();

            // Compatibility with existing data and UI
            if (value.Equals(
                "Scheduled",
                StringComparison.OrdinalIgnoreCase))
            {
                return AppointmentStatus.Booked.ToString();
            }

            var validStatus = Enum
                .GetNames<AppointmentStatus>()
                .FirstOrDefault(name =>
                    name.Equals(
                        value,
                        StringComparison.OrdinalIgnoreCase));

            if (validStatus == null)
            {
                throw new ArgumentException(
                    "Invalid appointment status.");
            }

            return validStatus;
        }

        // VALIDATE STATUS TRANSITION
        private static void ValidateStatusTransition(
            string currentStatus,
            string newStatus)
        {
            // Allow unchanged status
            if (currentStatus == newStatus)
            {
                return;
            }

            var isValid = currentStatus switch
            {
                "Booked" =>
                    newStatus == "CheckedIn" ||
                    newStatus == "Cancelled" ||
                    newStatus == "NoShow",

                "CheckedIn" =>
                    newStatus == "Completed",

                _ => false
            };

            if (!isValid)
            {
                throw new ArgumentException(
                    $"Cannot change status from {currentStatus} to {newStatus}.");
            }
        }

        // HANDLE DATABASE CONCURRENCY CONFLICTS
        private static bool IsBookingConflict(Exception ex)
        {
            for (Exception? current = ex;
                 current != null;
                 current = current.InnerException)
            {
                if (current is SqlException sqlEx &&
                    (sqlEx.Number == 1205 ||
                     sqlEx.Number == 2601 ||
                     sqlEx.Number == 2627))
                {
                    return true;
                }
            }

            return false;
        }

        // ENTITY TO DTO PROJECTION
        private static readonly
            Expression<Func<Appointment, AppointmentDto>>
                AppointmentProjection =
                    appointment => new AppointmentDto
                    {
                        Id = appointment.Id,

                        PatientId = appointment.PatientId,

                        DoctorId = appointment.DoctorId,

                        AppointmentDate =
                            appointment.AppointmentDate,

                        Status = appointment.Status == "Scheduled"
                            ? "Booked"
                            : appointment.Status,

                        Notes = appointment.Notes,

                        CreatedAt = appointment.CreatedAt,

                        UpdatedAt = appointment.UpdatedAt,

                        Patient = appointment.Patient == null
                            ? null
                            : new PatientDto
                            {
                                Id = appointment.Patient.Id,

                                MRN = appointment.Patient.MRN,

                                Name = appointment.Patient.Name,

                                Gender = appointment.Patient.Gender,

                                DateOfBirth =
                                    appointment.Patient.DateOfBirth,

                                Phone = appointment.Patient.Phone,

                                Address = appointment.Patient.Address,

                                BloodType =
                                    appointment.Patient.BloodType,

                                CreatedAt =
                                    appointment.Patient.CreatedAt,

                                UpdatedAt =
                                    appointment.Patient.UpdatedAt
                            },

                        Doctor = appointment.Doctor == null
                            ? null
                            : new DoctorDto
                            {
                                Id = appointment.Doctor.Id,

                                Name = appointment.Doctor.Name,

                                Specialization =
                                    appointment.Doctor.Specialization,

                                Phone = appointment.Doctor.Phone,

                                Email = appointment.Doctor.Email,

                                DepartmentId =
                                    appointment.Doctor.DepartmentId,

                                CreatedAt =
                                    appointment.Doctor.CreatedAt,

                                UpdatedAt =
                                    appointment.Doctor.UpdatedAt,

                                Department =
                                    appointment.Doctor.Department == null
                                    ? null
                                    : new DepartmentDto
                                    {
                                        Id =
                                            appointment.Doctor.Department.Id,

                                        Name =
                                            appointment.Doctor.Department.Name,

                                        Location =
                                            appointment.Doctor.Department.Location,

                                        CreatedAt =
                                            appointment.Doctor.Department.CreatedAt,

                                        UpdatedAt =
                                            appointment.Doctor.Department.UpdatedAt
                                    }
                            }
                    };
    }
}