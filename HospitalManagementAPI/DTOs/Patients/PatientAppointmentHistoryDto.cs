namespace HospitalManagementAPI.DTOs.Patients
{
    public class PatientAppointmentHistoryDto
    {
        public PatientDto Patient { get; set; } = new();

        public int TotalAppointments { get; set; }

        public int BookedAppointments { get; set; }

        public int CheckedInAppointments { get; set; }

        public int CompletedAppointments { get; set; }

        public int CancelledAppointments { get; set; }

        public int NoShowAppointments { get; set; }

        public List<PatientAppointmentDto> Appointments
        {
            get;
            set;
        } = new();
    }
}