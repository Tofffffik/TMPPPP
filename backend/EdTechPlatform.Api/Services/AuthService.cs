using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EdTechPlatform.Api.Domain.DTOs;
using EdTechPlatform.Api.Domain.Entities;
using EdTechPlatform.Api.Infrastructure;
using EdTechPlatform.Api.Patterns.Singleton;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EdTechPlatform.Api.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly UserSessionManager _sessionManager; // Singleton

    public AuthService(AppDbContext db, IConfiguration config, UserSessionManager sessionManager)
    {
        _db = db;
        _config = config;
        _sessionManager = sessionManager;
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            return null;

        if (!Enum.TryParse<UserRole>(req.Role, true, out var role))
            role = UserRole.Student;

        var user = new User
        {
            Username = req.Username,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            Role = role
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var token = GenerateToken(user);
        // Создаём сессию через Singleton UserSessionManager
        _sessionManager.CreateSession(user.Id, user.Username, user.Role.ToString());

        return new AuthResponse(token, user.Username, user.Role.ToString(), user.Id);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == req.Email);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return null;

        var token = GenerateToken(user);
        // Обновляем/создаём сессию через Singleton
        _sessionManager.CreateSession(user.Id, user.Username, user.Role.ToString());

        return new AuthResponse(token, user.Username, user.Role.ToString(), user.Id);
    }

    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "EdTechPlatform_SuperSecret_Key_2024"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("username", user.Username)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"] ?? "EdTechPlatform",
            audience: _config["Jwt:Audience"] ?? "EdTechPlatformUsers",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
