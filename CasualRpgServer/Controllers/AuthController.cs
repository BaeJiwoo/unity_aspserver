using CasualRpgServer.DTOs;
using CasualRpgServer.Responses;
using Microsoft.AspNetCore.Mvc;

namespace CasualRpgServer.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public ActionResult<ApiResponse<UserDto>> Login([FromBody] LoginRequest request)
    {
        if(request.Username != "player1" || request.Password != "1234")
        {
            var errorResponse = new ApiResponse<UserDto>
            {
                Success = false,
                Data = null,
                ErrorCode = "INVALID_LOGIN"
            };

            return Unauthorized(errorResponse);
        }

        var user = new UserDto
        {
            UserId = 1,
            Username = "player1",
            Nickname = "Knight",
            Level = 10
        };

        var response = new ApiResponse<UserDto>
        {
            Success = true,
            Data = user,
            ErrorCode = null
        };

        return Ok(response);
    }

    [HttpGet("me")]
    public ActionResult<ApiResponse<UserDto>> Me([FromQuery] int userId)
    {
        if(userId != 1)
        {
            var errorResponse = new ApiResponse<UserDto>
            {
                Success = false,
                Data = null,
                ErrorCode = "USER_NOT_FOUND"
            };

            return NotFound(errorResponse);
        }

        var user = new UserDto
        {
            UserId = 1,
            Username = "player1",
            Nickname = "Knight",
            Level = 10
        };

        var response = new ApiResponse<UserDto>
        {
            Success = true,
            Data = user,
            ErrorCode = null  
        };

        return Ok(response);
    }
}