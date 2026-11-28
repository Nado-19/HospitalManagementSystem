using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs.Prescriptions
{
    public class CreatePrescriptionDto
    {
        [Range(1, int.MaxValue)]
        public int AppointmentId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Medication { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Dosage { get; set; } = string.Empty;
    }
}