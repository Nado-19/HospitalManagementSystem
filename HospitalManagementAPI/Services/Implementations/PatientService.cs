using HospitalManagementAPI.Areas.Patients.Models;
using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Patients;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using System.Linq.Expressions;

namespace HospitalManagementAPI.Services.Implementations
{
    public class PatientService : IPatientService
    {
        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL - Search, Pagination and Sorting
        public async Task<PagedResult<PatientDto>> GetAllAsync(
            PaginationQuery query)
        {
            var patients = _context.Patients
                .AsNoTracking()
                .Where(p => !p.IsDeleted);

            // Search by Name or MRN
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                patients = patients.Where(p =>
                    p.Name.Contains(search) ||
                    p.MRN.Contains(search));
            }

            // Sorting
            patients = query.SortBy?.Trim().ToLowerInvariant() switch
            {
                "name" => query.Descending
                    ? patients.OrderByDescending(p => p.Name)
                        .ThenBy(p => p.Id)
                    : patients.OrderBy(p => p.Name)
                        .ThenBy(p => p.Id),

                "mrn" => query.Descending
                    ? patients.OrderByDescending(p => p.MRN)
                        .ThenBy(p => p.Id)
                    : patients.OrderBy(p => p.MRN)
                        .ThenBy(p => p.Id),

                "dateofbirth" => query.Descending
                    ? patients.OrderByDescending(p => p.DateOfBirth)
                        .ThenBy(p => p.Id)
                    : patients.OrderBy(p => p.DateOfBirth)
                        .ThenBy(p => p.Id),

                "createdat" => query.Descending
                    ? patients.OrderByDescending(p => p.CreatedAt)
                        .ThenBy(p => p.Id)
                    : patients.OrderBy(p => p.CreatedAt)
                        .ThenBy(p => p.Id),

                "id" => query.Descending
                    ? patients.OrderByDescending(p => p.Id)
                    : patients.OrderBy(p => p.Id),

                _ => patients.OrderByDescending(p => p.Id)
            };

            var totalCount = await patients.CountAsync();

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

                patients = skip >= totalCount
                    ? patients.Take(0)
                    : patients.Skip((int)skip).Take(pageSize);
            }

            var items = await patients
                .Select(PatientProjection)
                .ToListAsync();

            return new PagedResult<PatientDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Search = query.Search
            };
        }

        // GET BY ID
        public async Task<PatientDto?> GetByIdAsync(int id)
        {
            return await _context.Patients
                .AsNoTracking()
                .Where(p => p.Id == id && !p.IsDeleted)
                .Select(PatientProjection)
                .FirstOrDefaultAsync();
        }

        // CREATE
        public async Task<PatientDto> CreateAsync(
            CreatePatientDto dto)
        {
            ValidatePatient(
                dto.MRN,
                dto.Name,
                dto.Gender,
                dto.DateOfBirth);

            var mrn = dto.MRN.Trim().ToUpperInvariant();

            await ValidateMRNAsync(mrn);

            var patient = new Patient
            {
                MRN = mrn,
                Name = dto.Name.Trim(),
                Gender = dto.Gender.Trim(),
                DateOfBirth = dto.DateOfBirth.Date,
                Phone = dto.Phone?.Trim() ?? string.Empty,
                Address = dto.Address?.Trim() ?? string.Empty,
                BloodType = dto.BloodType?.Trim() ?? string.Empty,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                IsDeleted = false
            };

            _context.Patients.Add(patient);

            await SavePatientAsync();

            return MapToDto(patient);
        }

        // UPDATE
        public async Task<PatientDto?> UpdateAsync(
            int id, UpdatePatientDto dto)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p =>
                    p.Id == id && !p.IsDeleted);

            if (patient == null)
            {
                return null;
            }

            ValidatePatient(
                dto.MRN,
                dto.Name,
                dto.Gender,
                dto.DateOfBirth);

            var mrn = dto.MRN.Trim().ToUpperInvariant();

            await ValidateMRNAsync(mrn, id);

            patient.MRN = mrn;

            patient.Name = dto.Name.Trim();

            patient.Gender = dto.Gender.Trim();

            patient.DateOfBirth = dto.DateOfBirth.Date;

            patient.Phone =
                dto.Phone?.Trim() ?? string.Empty;

            patient.Address =
                dto.Address?.Trim() ?? string.Empty;

            patient.BloodType =
                dto.BloodType?.Trim() ?? string.Empty;

            patient.UpdatedAt = DateTime.UtcNow;

            await SavePatientAsync();

            return MapToDto(patient);
        }

        // HARD DELETE - All Environments
        public async Task<bool> DeleteAsync(int id)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

            if (patient == null)
            {
                return false;
            }

            // Check related appointments
            var hasAppointments = await _context.Appointments
                .AnyAsync(a => a.PatientId == id && !a.IsDeleted);

            if (hasAppointments)
            {
                throw new InvalidOperationException(
                    "Cannot delete a patient with related appointments.");
            }

            patient.IsDeleted = true;
            patient.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      sqlEx.Number == 547)
            {
                throw new InvalidOperationException(
                    "Cannot delete a patient with related records.", ex);
            }

            return true;
        }

        // GET PATIENT APPOINTMENT HISTORY
        public async Task<PatientAppointmentHistoryDto?>
            GetAppointmentHistoryAsync(int id)
        {
            var patient = await GetByIdAsync(id);

            if (patient == null)
            {
                return null;
            }

            var appointments = await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    a.PatientId == id &&
                    !a.IsDeleted)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.Id)
                .Select(a => new PatientAppointmentDto
                {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    DoctorId = a.DoctorId,

                    DoctorName = a.Doctor != null
                        ? a.Doctor.Name
                        : string.Empty,

                    Specialization = a.Doctor != null
                        ? a.Doctor.Specialization
                        : string.Empty,

                    AppointmentDate = a.AppointmentDate,

                    Status = a.Status == "Scheduled"
                        ? "Booked"
                        : a.Status,

                    Notes = a.Notes,
                    CreatedAt = a.CreatedAt,
                    UpdatedAt = a.UpdatedAt
                })
                .ToListAsync();

            return new PatientAppointmentHistoryDto
            {
                Patient = patient,

                TotalAppointments = appointments.Count,

                BookedAppointments = appointments.Count(a =>
                    a.Status == "Booked"),

                CheckedInAppointments = appointments.Count(a =>
                    a.Status == "CheckedIn"),

                CompletedAppointments = appointments.Count(a =>
                    a.Status == "Completed"),

                CancelledAppointments = appointments.Count(a =>
                    a.Status == "Cancelled"),

                NoShowAppointments = appointments.Count(a =>
                    a.Status == "NoShow"),

                Appointments = appointments
            };
        }

        // Validate patient information
        private static void ValidatePatient(
            string mrn,
            string name,
            string gender,
            DateTime dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(mrn))
            {
                throw new ArgumentException(
                    "MRN is required.");
            }

            if (mrn.Trim().Length > 30)
            {
                throw new ArgumentException(
                    "MRN cannot exceed 30 characters.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(
                    "Patient name is required.");
            }

            if (string.IsNullOrWhiteSpace(gender))
            {
                throw new ArgumentException(
                    "Gender is required.");
            }

            if (dateOfBirth == default)
            {
                throw new ArgumentException(
                    "Date of birth is required.");
            }

            if (dateOfBirth.Date > DateTime.UtcNow.Date)
            {
                throw new ArgumentException(
                    "Date of birth cannot be in the future.");
            }
        }

        // Validate unique MRN
        private async Task ValidateMRNAsync(
            string mrn, int? patientId = null)
        {
            var exists = await _context.Patients
                .AnyAsync(p =>
                    p.MRN == mrn &&
                    (!patientId.HasValue ||
                     p.Id != patientId.Value));

            if (exists)
            {
                throw new InvalidOperationException(
                    "MRN already exists.");
            }
        }

        // Handle duplicate MRN at database level
        private async Task SavePatientAsync()
        {
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx &&
                      (sqlEx.Number == 2601 ||
                       sqlEx.Number == 2627))
            {
                throw new InvalidOperationException(
                    "MRN already exists.", ex);
            }
        }

        // Entity to DTO Mapping
        private static PatientDto MapToDto(Patient patient)
        {
            return new PatientDto
            {
                Id = patient.Id,
                MRN = patient.MRN,
                Name = patient.Name,
                Gender = patient.Gender,
                DateOfBirth = patient.DateOfBirth,
                Phone = patient.Phone,
                Address = patient.Address,
                BloodType = patient.BloodType,
                CreatedAt = patient.CreatedAt,
                UpdatedAt = patient.UpdatedAt
            };
        }

        // Entity to DTO Projection
        private static readonly
            Expression<Func<Patient, PatientDto>> PatientProjection =
                patient => new PatientDto
                {
                    Id = patient.Id,
                    MRN = patient.MRN,
                    Name = patient.Name,
                    Gender = patient.Gender,
                    DateOfBirth = patient.DateOfBirth,
                    Phone = patient.Phone,
                    Address = patient.Address,
                    BloodType = patient.BloodType,
                    CreatedAt = patient.CreatedAt,
                    UpdatedAt = patient.UpdatedAt
                };
    }
}