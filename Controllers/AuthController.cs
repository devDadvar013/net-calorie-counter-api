using System.Security.Claims;
using CalorieCounter.Api.Dtos;
using CalorieCounter.Api.Exceptions;
using CalorieCounter.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CalorieCounter.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;

    public AuthController(AuthService auth) => _auth = auth;

    [HttpPost("register")]
    public Task<AuthResponse> Register([FromBody] RegisterRequest dto) =>
        _auth.RegisterAsync(dto);

    [HttpPost("login")]
    public Task<AuthResponse> Login([FromBody] LoginRequest dto) =>
        _auth.LoginAsync(dto);

    [HttpGet("me")]
    [Authorize]
    public async Task<UserResponse> Me()
    {
        var userId = User.FindFirstValue("sub")
            ?? throw new ApiException(
                StatusCodes.Status401Unauthorized,
                "توکن نامعتبر یا منقضی شده است",
                "Unauthorized");

        var user = await _auth.FindByIdAsync(userId);
        return user
            ?? throw new ApiException(
                StatusCodes.Status401Unauthorized,
                "توکن نامعتبر یا منقضی شده است",
                "Unauthorized");
    }
}
