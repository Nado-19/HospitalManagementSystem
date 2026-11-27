using System.ComponentModel.DataAnnotations;
using HospitalManagementAPI.DTOs.Common;

namespace HospitalManagementAPI.DTOs.Appointments
{
    public class AppointmentQuery : PaginationQuery
    {
        [Range(1, int.MaxValue)]
        public int? DoctorId { get; set; }

        [Range(1, int.MaxValue)]
        public int? PatientId { get; set; }

        public DateOnly? Date { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; }
    }
}