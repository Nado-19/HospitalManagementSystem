using System;
using System.Collections.Generic;

namespace HospitalManagementUI.Areas.Dashboard.Models
{
    public class DashboardViewModel
    {
        // Main statistics
        public int TotalDepartments { get; set; }

        public int TotalDoctors { get; set; }

        public int TotalPatients { get; set; }

        public int TotalAppointments { get; set; }

        // Appointment statistics
        public int BookedAppointments { get; set; }

        public int CheckedInAppointments { get; set; }

        public int CompletedAppointments { get; set; }

        public int CancelledAppointments { get; set; }

        public int NoShowAppointments { get; set; }

        public int TodayAppointments { get; set; }

        // Temporary compatibility with the old UI
        public int ScheduledAppointments { get; set; }

        // Latest 5 appointments
        public List<RecentAppointmentViewModel> RecentAppointments
        { get; set; } = new List<RecentAppointmentViewModel>();
    }

    public class RecentAppointmentViewModel
    {
        public int Id { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string DoctorName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}