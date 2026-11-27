using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs.Appointments
{
    public class UpdateAppointmentStatusDto
    {
        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = string.Empty;
    }
}