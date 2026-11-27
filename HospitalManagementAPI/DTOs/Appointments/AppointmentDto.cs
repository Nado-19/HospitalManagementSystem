using HospitalManagementAPI.DTOs.Doctors;
using HospitalManagementAPI.DTOs.Patients;

namespace HospitalManagementAPI.DTOs.Appointments
{
    public class AppointmentDto
    {
        public int Id { get; set; }

        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public DateTime AppointmentDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public PatientDto? Patient { get; set; }

        public DoctorDto? Doctor { get; set; }
    }
}