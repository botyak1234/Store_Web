using AuthService.Application.DTOs;
using AuthService.Application.Requests;

namespace AuthService.Application.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto> RegisterAsync(RegisterUserRequest request);
        Task<LoginResponseDto> LoginAsync(LoginRequest request);
    }
}
