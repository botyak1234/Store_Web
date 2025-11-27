using AuthService.Application.DTOs;
using AuthService.Application.Requests;
using AuthService.Application.Interfaces;

namespace AuthService.Application.Services
{
    public class AuthService : IAuthService
    {
        public Task<UserDto> RegisterAsync(RegisterUserRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<LoginResponseDto> LoginAsync(LoginRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
