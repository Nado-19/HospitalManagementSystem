namespace HospitalManagementAPI.DTOs.Reports
{
    public class DailySummaryDto
    {
        public DateOnly Date { get; set; }

        public int TotalAppointments { get; set; }

        public int BookedAppointments { get; set; }

        public int CheckedInAppointments { get; set; }

        public int CompletedAppointments { get; set; }

        public int CancelledAppointments { get; set; }

        public int NoShowAppointments { get; set; }

        public List<DepartmentSummaryDto> Departments
        { get; set; } = new();
    }
}