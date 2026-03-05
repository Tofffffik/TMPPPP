using System.Security.Claims;
using EdTechPlatform.Api.Domain.DTOs;
using EdTechPlatform.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EdTechPlatform.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService) => _authService = authService;

    /// <summary>Регистрация нового пользователя.</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        var result = await _authService.RegisterAsync(req);
        if (result == null) return Conflict(new { error = "Email уже используется." });
        return Ok(result);
    }

    /// <summary>Вход и получение JWT-токена.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var result = await _authService.LoginAsync(req);
        if (result == null) return Unauthorized(new { error = "Неверный email или пароль." });
        return Ok(result);
    }
}
