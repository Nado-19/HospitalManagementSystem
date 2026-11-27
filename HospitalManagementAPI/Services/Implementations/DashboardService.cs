using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Dashboard;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Services.Implementations
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(
            ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetDashboardAsync()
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

            // Today's date range
            var today = DateTime.Today;

            var tomorrow = today.AddDays(1);

            // Active appointments
            var appointments = _context.Appointments
                .AsNoTracking()
                .Where(a => !a.IsDeleted);

            // Calculate appointment statistics
            // in a single database query
            var statistics = await appointments
                .GroupBy(a => 1)
                .Select(g => new
                {
                    TotalAppointments = g.Count(),

                    BookedAppointments = g.Count(a =>
                        a.Status == "Booked" ||
                        a.Status == "Scheduled"),

                    CheckedInAppointments = g.Count(a =>
                        a.Status == "CheckedIn"),

                    CompletedAppointments = g.Count(a =>
                        a.Status == "Completed"),

                    CancelledAppointments = g.Count(a =>
                        a.Status == "Cancelled"),

                    NoShowAppointments = g.Count(a =>
                        a.Status == "NoShow"),

                    TodayAppointments = g.Count(a =>
                        a.AppointmentDate >= today &&
                        a.AppointmentDate < tomorrow)
                })
                .FirstOrDefaultAsync();

            // Latest 5 appointments
            var recentAppointments = await appointments
                .OrderByDescending(a => a.CreatedAt)
                .ThenByDescending(a => a.Id)
                .Take(5)
                .Select(a => new RecentAppointmentDto
                {
                    Id = a.Id,

                    PatientName = a.Patient != null
                        ? a.Patient.Name
                        : "Unknown Patient",

                    DoctorName = a.Doctor != null
                        ? a.Doctor.Name
                        : "Unknown Doctor",

                    AppointmentDate = a.AppointmentDate,

                    Status = a.Status == "Scheduled"
                        ? "Booked"
                        : a.Status
                })
                .ToListAsync();

            // Return dashboard DTO
            return new DashboardDto
            {
                TotalDepartments = totalDepartments,

                TotalDoctors = totalDoctors,

                TotalPatients = totalPatients,

                TotalAppointments =
                    statistics?.TotalAppointments ?? 0,

                BookedAppointments =
                    statistics?.BookedAppointments ?? 0,

                CheckedInAppointments =
                    statistics?.CheckedInAppointments ?? 0,

                CompletedAppointments =
                    statistics?.CompletedAppointments ?? 0,

                CancelledAppointments =
                    statistics?.CancelledAppointments ?? 0,

                NoShowAppointments =
                    statistics?.NoShowAppointments ?? 0,

                // Compatibility with existing UI
                ScheduledAppointments =
                    statistics?.BookedAppointments ?? 0,

                TodayAppointments =
                    statistics?.TodayAppointments ?? 0,

                RecentAppointments = recentAppointments
            };
        }
    }
}