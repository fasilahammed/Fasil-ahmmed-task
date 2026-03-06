using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;
    private readonly Dictionary<string, (string Password, string UserId, string Role)> _users;

    public AuthService(IConfiguration config)
    {
        _config = config;
        
        // Load hardcoded users from configuration
        var usersList = _config.GetSection("HardcodedUsers").Get<List<HardcodedUserConfig>>();
        _users = usersList?.ToDictionary(
            u => u.Username,
            u => (u.Password, u.UserId, u.Role)
        ) ?? new Dictionary<string, (string, string, string)>();
    }

    public ApiResponse<string> Login(LoginRequest request)
    {
        if (!_users.TryGetValue(request.Username, out var user))
            return ApiResponse<string>.Fail("Invalid credentials.");

        if (user.Password != request.Password)
            return ApiResponse<string>.Fail("Invalid credentials.");

        var token = GenerateJwtToken(user.UserId, request.Username, user.Role);
        return ApiResponse<string>.Ok(token, "Login successful.");
    }

    private string GenerateJwtToken(string userId, string username, string role)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Name, username),
            new Claim(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(60),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private class HardcodedUserConfig
    {
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
