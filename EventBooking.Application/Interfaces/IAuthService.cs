namespace EventBooking.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> Register(RegisterDto dto);
        Task<AuthResponseDto> Login(LoginDto dto);
        Task<UserProfileDto> GetCurrentUser(string userId);
    }
}