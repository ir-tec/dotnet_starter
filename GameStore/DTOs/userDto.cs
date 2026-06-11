using System.ComponentModel.DataAnnotations;

namespace GameStore.DTOs;


// For registration
public record RegisterDto(
    [Required][EmailAddress] string Email,
    [Required][MinLength(3)] string Username,
    [Required][MinLength(6)] string Password
);

// For login
public record LoginDto(
    [Required] string UsernameOrEmail,
    [Required] string Password
);

// Response after login
public record AuthResponseDto(
    string Token,
    string Username,
    string Email,
    string Role,
    DateTime ExpiresAt
);