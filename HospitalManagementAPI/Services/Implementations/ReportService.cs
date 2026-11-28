using HospitalManagementAPI.Data;
using HospitalManagementAPI.DTOs.Reports;
using HospitalManagementAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementAPI.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DailySummaryDto> GetDailySummaryAsync(
            DateOnly date)
        {
            if (date == DateOnly.MaxValue)
            {
                throw new ArgumentException(
                    "The selected date is invalid.");
            }

            var startDate = date.ToDateTime(
                TimeOnly.MinValue);

            var endDate = startDate.AddDays(1);

            var appointments = await _context.Appointments
                .AsNoTracking()
                .Where(a =>
                    !a.IsDeleted &&
                    a.AppointmentDate >= startDate &&
                    a.AppointmentDate < endDate)
                .GroupBy(a => new
                {
                    DepartmentId = a.Doctor!.DepartmentId,
                    DepartmentName = a.Doctor.Department!.Name
                })
                .Select(g => new DepartmentSummaryDto
                {
                    DepartmentId = g.Key.DepartmentId,

                    DepartmentName = g.Key.DepartmentName,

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
                        a.Status == "NoShow")
                })
                .OrderBy(d => d.DepartmentName)
                .ToListAsync();

            return new DailySummaryDto
            {
                Date = date,

                TotalAppointments = appointments.Sum(d =>
                    d.TotalAppointments),

                BookedAppointments = appointments.Sum(d =>
                    d.BookedAppointments),

                CheckedInAppointments = appointments.Sum(d =>
                    d.CheckedInAppointments),

                CompletedAppointments = appointments.Sum(d =>
                    d.CompletedAppointments),

                CancelledAppointments = appointments.Sum(d =>
                    d.CancelledAppointments),

                NoShowAppointments = appointments.Sum(d =>
                    d.NoShowAppointments),

                Departments = appointments
            };
        }
    }
}