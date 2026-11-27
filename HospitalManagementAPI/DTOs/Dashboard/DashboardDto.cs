namespace HospitalManagementAPI.DTOs.Dashboard
{
    public class DashboardDto
    {
        public int TotalDepartments { get; set; }

        public int TotalDoctors { get; set; }

        public int TotalPatients { get; set; }

        public int TotalAppointments { get; set; }

        public int BookedAppointments { get; set; }

        public int CheckedInAppointments { get; set; }

        public int CompletedAppointments { get; set; }

        public int CancelledAppointments { get; set; }

        public int NoShowAppointments { get; set; }

        // Compatibility with existing UI
        public int ScheduledAppointments { get; set; }

        public int TodayAppointments { get; set; }

        public List<RecentAppointmentDto> RecentAppointments
        {
            get;
            set;
        } = new();
    }
}