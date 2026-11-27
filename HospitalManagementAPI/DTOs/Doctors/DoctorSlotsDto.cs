namespace HospitalManagementAPI.DTOs.Doctors
{
    public class DoctorSlotsDto
    {
        public int DoctorId { get; set; }

        public DateOnly Date { get; set; }

        public List<string> AvailableSlots { get; set; } = new();

        public bool IsFullyBooked { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}