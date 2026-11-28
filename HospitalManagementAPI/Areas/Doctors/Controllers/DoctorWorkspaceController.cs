using System.Security.Claims;
using HospitalManagementAPI.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Areas.Doctors.Controllers
{
    [Area("Doctors")]
    [Route("api/doctor-workspace")]
    [ApiController]
    [Authorize(Roles = "Doctor")]
    public class DoctorWorkspaceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DoctorWorkspaceController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        private async Task<int?> GetDoctorIdAsync()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var claim = User.FindFirst("DoctorId")?.Value;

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

        [HttpGet("appointments")]
        public async Task<IActionResult> GetAppointments()
        {
            var doctorId = await GetDoctorIdAsync();

            if (!doctorId.HasValue)
            {
                return Forbid();
            }

            var appointments = await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    !a.IsDeleted &&
                    a.DoctorId == doctorId.Value)
                .OrderByDescending(a => a.AppointmentDate)
                .Select(a => new
                {
                    a.Id,
                    a.PatientId,
                    PatientName = a.Patient!.Name,
                    a.AppointmentDate,
                    Status = a.Status == "Scheduled"
                        ? "Booked"
                        : a.Status,
                    a.Notes
                })
                .ToListAsync();

            return Ok(appointments);
        }

        [HttpGet("prescriptions")]
        public async Task<IActionResult> GetPrescriptions()
        {
            var doctorId = await GetDoctorIdAsync();

            if (!doctorId.HasValue)
            {
                return Forbid();
            }

            var prescriptions = await _context.Prescriptions
                .AsNoTracking()
                .Where(p =>
                    !p.IsDeleted &&
                    !p.Appointment!.IsDeleted &&
                    p.Appointment.DoctorId == doctorId.Value)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new
                {
                    p.Id,
                    p.AppointmentId,
                    PatientName =
                        p.Appointment!.Patient!.Name,
                    p.Medication,
                    p.Dosage,
                    p.CreatedAt
                })
                .ToListAsync();

            return Ok(prescriptions);
        }
    }
}