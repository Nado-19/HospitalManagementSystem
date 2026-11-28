using System.ComponentModel.DataAnnotations;
using HospitalManagementAPI.Areas.Appointments.Models;

namespace HospitalManagementAPI.Areas.Prescriptions.Models
{
    public class Prescription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int AppointmentId { get; set; }

        public Appointment? Appointment { get; set; }

        [Required]
        [MaxLength(200)]
        public string Medication { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Dosage { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}