using Microsoft.Extensions.Configuration;
using TaskManagement.Application.Common;
using TaskManagement.Application.DTOs;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IConfiguration _config;
    private readonly IJwtService _jwtService;
    private readonly Dictionary<string, (string Password, string UserId, string Role)> _users;

    public AuthService(IConfiguration config, IJwtService jwtService)
    {
        _config = config;
        _jwtService = jwtService;
        
        var usersList = _config.GetSection("Users").Get<List<UserConfig>>();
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

        var token = _jwtService.GenerateToken(user.UserId, request.Username, user.Role);
        return ApiResponse<string>.Ok(token, "Login successful.");
    }

    private class UserConfig
    {
        public string UserId { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
