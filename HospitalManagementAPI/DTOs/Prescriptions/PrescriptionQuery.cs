using System.ComponentModel.DataAnnotations;
using HospitalManagementAPI.DTOs.Common;

namespace HospitalManagementAPI.DTOs.Prescriptions
{
    public class PrescriptionQuery : PaginationQuery
    {
        [Range(1, int.MaxValue)]
        public int? AppointmentId { get; set; }

        [Range(1, int.MaxValue)]
        public int? PatientId { get; set; }

        [Range(1, int.MaxValue)]
        public int? DoctorId { get; set; }
    }
}