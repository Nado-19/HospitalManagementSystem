using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs.Doctors
{
    public class CreateDoctorDto
    {
        [Required(ErrorMessage = "Doctor name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is required.")]
        [MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Phone { get; set; }

        [MaxLength(150)]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string? Email { get; set; }

        [Range(1, int.MaxValue,
            ErrorMessage = "A valid department is required.")]
        public int DepartmentId { get; set; }
    }
}