using System.ComponentModel.DataAnnotations;

namespace HospitalManagementAPI.DTOs.Common
{
    public class PaginationQuery
    {
        [Range(1, int.MaxValue)]
        public int? Page { get; set; }

        [Range(1, 100)]
        public int? PageSize { get; set; }

        public string? Search { get; set; }

        public string? SortBy { get; set; }

        public bool Descending { get; set; } = false;
    }
}