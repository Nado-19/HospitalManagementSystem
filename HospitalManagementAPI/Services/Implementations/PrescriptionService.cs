using System.Data;
using System.Linq.Expressions;
using HospitalManagementAPI.Areas.Prescriptions.Models;
using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Common;
using HospitalManagementAPI.DTOs.Prescriptions;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Services.Implementations
{
    public class PrescriptionService : IPrescriptionService
    {
        private readonly ApplicationDbContext _context;

        public PrescriptionService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL PRESCRIPTIONS
        public async Task<PagedResult<PrescriptionDto>> GetAllAsync(
            PrescriptionQuery query)
        {
            var prescriptions = _context.Prescriptions
                .AsNoTracking()
                .Where(p =>
                    !p.IsDeleted &&
                    p.Appointment != null &&
                    !p.Appointment.IsDeleted);

            // Filter by appointment
            if (query.AppointmentId.HasValue)
            {
                prescriptions = prescriptions.Where(p =>
                    p.AppointmentId == query.AppointmentId.Value);
            }

            // Filter by patient
            if (query.PatientId.HasValue)
            {
                prescriptions = prescriptions.Where(p =>
                    p.Appointment!.PatientId ==
                    query.PatientId.Value);
            }

            // Filter by doctor
            if (query.DoctorId.HasValue)
            {
                prescriptions = prescriptions.Where(p =>
                    p.Appointment!.DoctorId ==
                    query.DoctorId.Value);
            }

            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();

                prescriptions = prescriptions.Where(p =>
                    p.Medication.Contains(search) ||
                    p.Dosage.Contains(search) ||
                    (
                        p.Appointment!.Patient != null &&
                        p.Appointment.Patient.Name.Contains(search)
                    ) ||
                    (
                        p.Appointment!.Doctor != null &&
                        p.Appointment.Doctor.Name.Contains(search)
                    ));
            }

            // Sorting
            prescriptions = query.SortBy?
                .Trim()
                .ToLowerInvariant() switch
            {
                "medication" => query.Descending
                    ? prescriptions
                        .OrderByDescending(p => p.Medication)
                        .ThenBy(p => p.Id)
                    : prescriptions
                        .OrderBy(p => p.Medication)
                        .ThenBy(p => p.Id),

                "dosage" => query.Descending
                    ? prescriptions
                        .OrderByDescending(p => p.Dosage)
                        .ThenBy(p => p.Id)
                    : prescriptions
                        .OrderBy(p => p.Dosage)
                        .ThenBy(p => p.Id),

                "appointmentid" => query.Descending
                    ? prescriptions
                        .OrderByDescending(p => p.AppointmentId)
                        .ThenBy(p => p.Id)
                    : prescriptions
                        .OrderBy(p => p.AppointmentId)
                        .ThenBy(p => p.Id),

                "createdat" => query.Descending
                    ? prescriptions
                        .OrderByDescending(p => p.CreatedAt)
                        .ThenByDescending(p => p.Id)
                    : prescriptions
                        .OrderBy(p => p.CreatedAt)
                        .ThenBy(p => p.Id),

                "id" => query.Descending
                    ? prescriptions.OrderByDescending(p => p.Id)
                    : prescriptions.OrderBy(p => p.Id),

                _ => prescriptions
                    .OrderByDescending(p => p.CreatedAt)
                    .ThenByDescending(p => p.Id)
            };

            var totalCount =
                await prescriptions.CountAsync();

            var usePagination =
                query.Page.HasValue ||
                query.PageSize.HasValue;

            var page = query.Page ?? 1;

            var pageSize = query.PageSize ??
                (usePagination
                    ? 10
                    : Math.Max(totalCount, 1));

            // Pagination
            if (usePagination)
            {
                var skip = (long)(page - 1) * pageSize;

                prescriptions = skip >= totalCount
                    ? prescriptions.Take(0)
                    : prescriptions
                        .Skip((int)skip)
                        .Take(pageSize);
            }

            var items = await prescriptions
                .Select(PrescriptionProjection)
                .ToListAsync();

            return new PagedResult<PrescriptionDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                Search = query.Search
            };
        }

        // GET BY ID
        public async Task<PrescriptionDto?> GetByIdAsync(
            int id)
        {
            return await _context.Prescriptions
                .AsNoTracking()
                .Where(p =>
                    p.Id == id &&
                    !p.IsDeleted &&
                    p.Appointment != null &&
                    !p.Appointment.IsDeleted)
                .Select(PrescriptionProjection)
                .FirstOrDefaultAsync();
        }

        // CREATE PRESCRIPTION
        public async Task<PrescriptionDto> CreateAsync(
            CreatePrescriptionDto dto)
        {
            ValidatePrescription(
                dto.Medication,
                dto.Dosage);

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var appointment = await _context.Appointments
                .AsNoTracking()
                .FirstOrDefaultAsync(a =>
                    a.Id == dto.AppointmentId &&
                    !a.IsDeleted);

            if (appointment == null)
            {
                throw new ArgumentException(
                    "Appointment does not exist.");
            }

            // Only checked-in or completed appointments
            // can receive prescriptions.
            if (appointment.Status != "CheckedIn" &&
                appointment.Status != "Completed")
            {
                throw new InvalidOperationException(
                    "Prescriptions can only be created for " +
                    "checked-in or completed appointments.");
            }

            var prescription = new Prescription
            {
                AppointmentId = dto.AppointmentId,
                Medication = dto.Medication.Trim(),
                Dosage = dto.Dosage.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null,
                IsDeleted = false
            };

            _context.Prescriptions.Add(prescription);

            await _context.SaveChangesAsync();

            var result = await GetByIdAsync(prescription.Id);

            await transaction.CommitAsync();

            return result!;
        }

        // UPDATE PRESCRIPTION
        public async Task<PrescriptionDto?> UpdateAsync(
            int id,
            UpdatePrescriptionDto dto)
        {
            var prescription = await _context.Prescriptions
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    !p.IsDeleted &&
                    p.Appointment != null &&
                    !p.Appointment.IsDeleted);

            if (prescription == null)
            {
                return null;
            }

            ValidatePrescription(
                dto.Medication,
                dto.Dosage);

            prescription.Medication =
                dto.Medication.Trim();

            prescription.Dosage =
                dto.Dosage.Trim();

            prescription.UpdatedAt =
                DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        // SOFT DELETE PRESCRIPTION
        public async Task<bool> DeleteAsync(int id)
        {
            var prescription = await _context.Prescriptions
                .FirstOrDefaultAsync(p =>
                    p.Id == id &&
                    !p.IsDeleted);

            if (prescription == null)
            {
                return false;
            }

            prescription.IsDeleted = true;

            prescription.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }

        // VALIDATE PRESCRIPTION
        private static void ValidatePrescription(
            string medication,
            string dosage)
        {
            if (string.IsNullOrWhiteSpace(medication))
            {
                throw new ArgumentException(
                    "Medication is required.");
            }

            if (medication.Trim().Length > 200)
            {
                throw new ArgumentException(
                    "Medication cannot exceed 200 characters.");
            }

            if (string.IsNullOrWhiteSpace(dosage))
            {
                throw new ArgumentException(
                    "Dosage is required.");
            }

            if (dosage.Trim().Length > 200)
            {
                throw new ArgumentException(
                    "Dosage cannot exceed 200 characters.");
            }
        }

        // ENTITY TO DTO PROJECTION
        private static readonly
            Expression<Func<Prescription, PrescriptionDto>>
                PrescriptionProjection =
                    prescription => new PrescriptionDto
                    {
                        Id = prescription.Id,

                        AppointmentId =
                            prescription.AppointmentId,

                        PatientName =
                            prescription.Appointment != null &&
                            prescription.Appointment.Patient != null
                                ? prescription.Appointment.Patient.Name
                                : string.Empty,

                        DoctorName =
                            prescription.Appointment != null &&
                            prescription.Appointment.Doctor != null
                                ? prescription.Appointment.Doctor.Name
                                : string.Empty,

                        AppointmentDate =
                            prescription.Appointment != null
                                ? prescription.Appointment.AppointmentDate
                                : default,

                        Medication = prescription.Medication,

                        Dosage = prescription.Dosage,

                        CreatedAt = prescription.CreatedAt,

                        UpdatedAt = prescription.UpdatedAt
                    };
    }
}