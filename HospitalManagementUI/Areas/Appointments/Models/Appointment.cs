using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementUI.Areas.Appointments.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Scheduled";

        [MaxLength(500)]
        public string Notes { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public AppointmentPatient? Patient { get; set; }

        public AppointmentDoctor? Doctor { get; set; }
    }

    public class AppointmentPatient
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }

    public class AppointmentDoctor
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Specialization { get; set; }
            = string.Empty;
    }
}