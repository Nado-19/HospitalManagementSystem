namespace HospitalManagementUI.Areas.Patients.Models
{
    public class PatientPaginationViewModel
    {
        public List<Patient> Items { get; set; } = new();

        public int TotalCount { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalPages { get; set; }

        public string Search { get; set; } = string.Empty;

        public bool HasPreviousPage => Page > 1;

        public bool HasNextPage => Page < TotalPages;
    }
}