
namespace HospitalManagementUI.Areas.Patients.Models
{
    public class PatientHistoryViewModel
    {
        public Patient Patient { get; set; } = new();

        public int TotalAppointments { get; set; }

        public int BookedAppointments { get; set; }

        public int CheckedInAppointments { get; set; }

        public int CompletedAppointments { get; set; }

        public int CancelledAppointments { get; set; }

        public int NoShowAppointments { get; set; }

        public List<PatientAppointmentHistoryItem> Appointments
        {
            get;
            set;
        } = new();
    }

    public class PatientAppointmentHistoryItem
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public string DoctorName { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
