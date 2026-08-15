using CasualRpgServer.DTOs;
using CasualRpgServer.Responses;
using CasualRpgServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace CasualRpgServer.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Login(
        [FromBody] LoginRequest request)
    {
        var response = await _authService.LoginAsync(request);

        return response.Success
            ? Ok(response)
            : Unauthorized(response);
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<RegisterResponse>>> Register(
        [FromBody] RegisterRequest request)
    {
        var response = await _authService.RegisterAsync(request);

        return response.ErrorCode switch
        {
            null => Ok(response),
            "EMAIL_ALREADY_EXISTS" => Conflict(response),
            _ => BadRequest(response)
        };
    }

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserDto>>> Me(
        [FromQuery] int userId)
    {
        var response = await _authService.GetUserAsync(userId);

        return response.Success
            ? Ok(response)
            : NotFound(response);
    }
}
