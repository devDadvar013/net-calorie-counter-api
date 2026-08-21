using CalorieCounter.Api.Dtos;
using CalorieCounter.Api.Exceptions;
using CalorieCounter.Api.Models;
using Microsoft.AspNetCore.Http;
using MongoDB.Driver;

namespace CalorieCounter.Api.Services;

public class AuthService
{
    private readonly IMongoCollection<User> _users;
    private readonly TokenService _tokens;

    public AuthService(IMongoDatabase db, TokenService tokens)
    {
        _users = db.GetCollection<User>("users");
        _tokens = tokens;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest dto)
    {
        var existing = await _users.Find(u => u.Email == dto.Email).FirstOrDefaultAsync();
        if (existing != null)
        {
            throw new ApiException(
                StatusCodes.Status409Conflict,
                "این ایمیل قبلاً ثبت شده است",
                "Conflict");
        }

        var user = new User
        {
            Email = dto.Email,
            Name = string.IsNullOrWhiteSpace(dto.Name) ? PrettyName(dto.Email) : dto.Name,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password, workFactor: 10),
            Goal = 2000,
        };

        await _users.InsertOneAsync(user);

        return new AuthResponse
        {
            Token = _tokens.Create(user.Id, user.Email),
            User = ToPublic(user),
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest dto)
    {
        var user = await _users.Find(u => u.Email == dto.Email).FirstOrDefaultAsync();
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new ApiException(
                StatusCodes.Status401Unauthorized,
                "ایمیل یا رمز عبور اشتباه است",
                "Unauthorized");
        }

        return new AuthResponse
        {
            Token = _tokens.Create(user.Id, user.Email),
            User = ToPublic(user),
        };
    }

    public async Task<UserResponse?> FindByIdAsync(string id)
    {
        var user = await _users.Find(u => u.Id == id).FirstOrDefaultAsync();
        return user == null ? null : ToPublic(user);
    }

    private static UserResponse ToPublic(User user) => new()
    {
        Id = user.Id,
        Email = user.Email,
        Name = user.Name,
    };

    private static string PrettyName(string email)
    {
        var raw = email.Split('@')[0]
            .Replace(".", " ")
            .Replace("_", " ")
            .Replace("-", " ")
            .Trim();

        return raw.Length == 0 ? raw : char.ToUpper(raw[0]) + raw[1..];
    }
}
