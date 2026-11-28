namespace HospitalManagementAPI.DTOs.Prescriptions
{
    public class PrescriptionDto
    {
        public int Id { get; set; }

        public int AppointmentId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public string DoctorName { get; set; } = string.Empty;

        public DateTime AppointmentDate { get; set; }

        public string Medication { get; set; } = string.Empty;

        public string Dosage { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}