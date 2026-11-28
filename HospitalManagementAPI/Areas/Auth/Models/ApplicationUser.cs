using Microsoft.AspNetCore.Identity;

namespace HospitalManagementAPI.Areas.Auth.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        public int? DoctorId { get; set; }
    }
}