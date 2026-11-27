using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs.Patients
{
    public class CreatePatientDto
    {
        [Required]
        [MaxLength(30)]
        public string MRN { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        [MaxLength(100)]
        public string? BloodType { get; set; }
    }
}