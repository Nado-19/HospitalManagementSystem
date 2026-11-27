using HospitalManagementAPI.DTOs.Departments;

namespace HospitalManagementAPI.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Specialization { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public DepartmentDto? Department { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}