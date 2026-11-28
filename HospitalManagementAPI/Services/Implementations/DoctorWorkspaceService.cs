using System.Security.Claims;
using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Doctors;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Services.Implementations
{
    public class DoctorWorkspaceService : IDoctorWorkspaceService
    {
        private readonly ApplicationDbContext _context;

        public DoctorWorkspaceService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<int?> GetDoctorIdAsync(ClaimsPrincipal user)
        {
            var userId = user.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var claim = user.FindFirst("DoctorId")?.Value;

            if (userId == null ||
                !int.TryParse(claim, out int doctorId))
            {
                return null;
            }

            var valid = await _context.Users.AnyAsync(u =>
                u.Id == userId &&
                u.DoctorId == doctorId);

            var active = await _context.Doctors.AnyAsync(d =>
                d.Id == doctorId &&
                !d.IsDeleted);

            return valid && active ? doctorId : null;
        }
        public async Task<List<DoctorAppointmentDto>?> GetAppointmentsAsync(ClaimsPrincipal user)
        {
            var doctorId = await GetDoctorIdAsync(user);

            if (!doctorId.HasValue)
            {
                return null;
            }

            var appointments = await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    !a.IsDeleted &&
                    a.DoctorId == doctorId.Value)
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new DoctorAppointmentDto {
                    Id = a.Id,
                    PatientId = a.PatientId,
                    PatientName = a.Patient!.Name,
                    AppointmentDate = a.AppointmentDate,
                    Status = a.Status == "Scheduled"
                        ? "Booked"
                        : a.Status,
                    Notes = a.Notes
                })
                .ToListAsync();

            return appointments;
        }
        public async Task<List<DoctorPrescriptionDto>?> GetPrescriptionsAsync(ClaimsPrincipal user)
        {
            var doctorId = await GetDoctorIdAsync(user);

            if (!doctorId.HasValue)
            {
                return null;
            }

            var prescriptions = await _context.Prescriptions
                .AsNoTracking()
                .Where(p =>
                    !p.IsDeleted &&
                    !p.Appointment!.IsDeleted &&
                    p.Appointment.DoctorId == doctorId.Value)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new DoctorPrescriptionDto {
                    Id = p.Id,
                    AppointmentId = p.AppointmentId,
                    PatientName =
                        p.Appointment!.Patient!.Name,
                    Medication = p.Medication,
                    Dosage = p.Dosage,
                    CreatedAt = p.CreatedAt
                })
                .ToListAsync();

            return prescriptions;
        }
    }
}