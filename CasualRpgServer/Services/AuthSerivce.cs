using CasualRpgServer.Data;
using CasualRpgServer.DTOs;
using CasualRpgServer.Models;
using CasualRpgServer.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using System.ComponentModel.DataAnnotations;

namespace CasualRpgServer.Services;

public class AuthService : IAuthService
{
    private readonly GameDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthService(GameDbContext db, IPasswordHasher<User> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)
    {
        if (!new EmailAddressAttribute().IsValid(request.Email))
            return Failure<RegisterResponse>("INVALID_EMAIL");

        if (request.Password.Length < 8)
            return Failure<RegisterResponse>("WEAK_PASSWORD");

        if (await _db.Users.AnyAsync(user => user.Email == request.Email))
            return Failure<RegisterResponse>("EMAIL_ALREADY_EXISTS");

        var user = new User
        {
            Email = request.Email,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);
        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (
            ex.InnerException is MySqlException mysqlEx &&
            mysqlEx.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            return Failure<RegisterResponse>("EMAIL_ALREADY_EXISTS");
        }

        return Success(new RegisterResponse
        {
            UserId = user.Id,
            Email = user.Email,
            CreatedAt = user.CreatedAt
        });
    }

    public async Task<ApiResponse<UserDto>> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.SingleOrDefaultAsync(user => user.Email == request.Email);

        if (user is null)
            return Failure<UserDto>("INVALID_LOGIN");

        var verification = _passwordHasher.VerifyHashedPassword(
            user, user.PasswordHash, request.Password);

        if (verification == PasswordVerificationResult.Failed)
            return Failure<UserDto>("INVALID_LOGIN");

        user.LastLoginAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Success(ToDto(user));
    }

    public async Task<ApiResponse<UserDto>> GetUserAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId);

        return user is null
            ? Failure<UserDto>("USER_NOT_FOUND")
            : Success(ToDto(user));
    }

    private static UserDto ToDto(User user) => new()
    {
        UserId = user.Id,
        Email = user.Email,
        CreatedAt = user.CreatedAt,
        LastLoginAt = user.LastLoginAt
    };

    private static ApiResponse<T> Success<T>(T data) => new()
    {
        Success = true,
        Data = data
    };

    private static ApiResponse<T> Failure<T>(string errorCode) => new()
    {
        Success = false,
        ErrorCode = errorCode
    };
}
