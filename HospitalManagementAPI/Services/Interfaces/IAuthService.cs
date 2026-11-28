using HospitalManagementAPI.DTOs.Auth;

namespace HospitalManagementAPI.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto?> LoginAsync(LoginDto dto);
    }
}