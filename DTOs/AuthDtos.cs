using System.ComponentModel.DataAnnotations;

namespace mimsAPI.DTOs;

public record RegisterRequest(
    [Required][StringLength(100, MinimumLength = 3)] string Username,
    [Required][StringLength(100, MinimumLength = 6)] string Password);

public record LoginRequest(
    [Required] string Username,
    [Required] string Password);

public record LoginResponse(string Token, string Username, DateTime ExpiresAt);
