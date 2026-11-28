namespace HospitalManagementAPI.DTOs.Reports
{
    public class DepartmentSummaryDto
    {
        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; }
            = string.Empty;

        public int TotalAppointments { get; set; }

        public int BookedAppointments { get; set; }

        public int CheckedInAppointments { get; set; }

        public int CompletedAppointments { get; set; }

        public int CancelledAppointments { get; set; }

        public int NoShowAppointments { get; set; }
    }
}