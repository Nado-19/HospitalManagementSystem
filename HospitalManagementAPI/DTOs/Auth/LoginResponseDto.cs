namespace HospitalManagementAPI.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public DateTime ExpiresAt { get; set; }

        public IList<string> Roles { get; set; }
            = new List<string>();
    }
}