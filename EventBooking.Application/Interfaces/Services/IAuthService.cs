using EventBooking.Application.DTOs.Auth;

namespace EventBooking.Application.Interfaces.Services
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto dto);
        Task<AuthResponseDto> Login(LoginDto dto);
        Task<UserProfileDto> GetCurrentUser(string userId);
    }
}