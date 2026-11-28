using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs.Prescriptions
{
    public class UpdatePrescriptionDto
    {
        [Required]
        [MaxLength(200)]
        public string Medication { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Dosage { get; set; } = string.Empty;
    }
}