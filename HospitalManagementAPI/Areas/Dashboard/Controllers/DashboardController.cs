using HospitalManagementAPI.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Areas.Dashboard.Controllers
{
    [Area("Dashboard")]
    [Route("api/[area]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Dashboard
        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            // Total active departments
            var totalDepartments = await _context.Departments
                .CountAsync(d => !d.IsDeleted);

            // Total active doctors
            var totalDoctors = await _context.Doctors
                .CountAsync(d => !d.IsDeleted);

            // Total active patients
            var totalPatients = await _context.Patients
                .CountAsync(p => !p.IsDeleted);

            // Total active appointments
            var totalAppointments = await _context.Appointments
                .CountAsync(a => !a.IsDeleted);

            // Booked appointments
            // Include old Scheduled appointments
            var bookedAppointments = await _context.Appointments
                .CountAsync(a =>
                    !a.IsDeleted &&
                    (a.Status == "Booked" ||
                     a.Status == "Scheduled"));

            // Checked In appointments
            var checkedInAppointments = await _context.Appointments
                .CountAsync(a =>
                    !a.IsDeleted &&
                    a.Status == "CheckedIn");

            // Completed appointments
            var completedAppointments = await _context.Appointments
                .CountAsync(a =>
                    !a.IsDeleted &&
                    a.Status == "Completed");

            // Cancelled appointments
            var cancelledAppointments = await _context.Appointments
                .CountAsync(a =>
                    !a.IsDeleted &&
                    a.Status == "Cancelled");

            // No Show appointments
            var noShowAppointments = await _context.Appointments
                .CountAsync(a =>
                    !a.IsDeleted &&
                    a.Status == "NoShow");

            // Today's appointments
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var todayAppointments = await _context.Appointments
                .CountAsync(a =>
                    !a.IsDeleted &&
                    a.AppointmentDate >= today &&
                    a.AppointmentDate < tomorrow);

            // Latest 5 appointments
            var recentAppointments = await _context.Appointments
                .AsNoTracking()
                .Where(a => !a.IsDeleted)
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.CreatedAt)
                .ThenByDescending(a => a.Id)
                .Take(5)
                .Select(a => new
                {
                    a.Id,

                    PatientName = a.Patient != null
                        ? a.Patient.Name
                        : "Unknown Patient",

                    DoctorName = a.Doctor != null
                        ? a.Doctor.Name
                        : "Unknown Doctor",

                    a.AppointmentDate,

                    Status = a.Status == "Scheduled"
                        ? "Booked"
                        : a.Status
                })
                .ToListAsync();

            return Ok(new
            {
                TotalDepartments = totalDepartments,
                TotalDoctors = totalDoctors,
                TotalPatients = totalPatients,
                TotalAppointments = totalAppointments,

                BookedAppointments = bookedAppointments,
                CheckedInAppointments = checkedInAppointments,
                CompletedAppointments = completedAppointments,
                CancelledAppointments = cancelledAppointments,
                NoShowAppointments = noShowAppointments,

                // Temporary compatibility with the old UI
                ScheduledAppointments = bookedAppointments,

                TodayAppointments = todayAppointments,
                RecentAppointments = recentAppointments
            });
        }
    }
}