using System.ComponentModel.DataAnnotations;
using HospitalManagementAPI.DTOs.Common;

namespace HospitalManagementAPI.DTOs.Doctors
{
    public class DoctorQuery : PaginationQuery
    {
        [Range(1, int.MaxValue)]
        public int? DepartmentId { get; set; }

        public string? Specialty { get; set; }
    }
}