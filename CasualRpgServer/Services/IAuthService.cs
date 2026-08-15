using CasualRpgServer.DTOs;
using CasualRpgServer.Responses;

namespace CasualRpgServer.Services;

public interface IAuthService
{
    Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request);
    Task<ApiResponse<UserDto>> LoginAsync(LoginRequest request);
    Task<ApiResponse<UserDto>> GetUserAsync(int userId);
}
