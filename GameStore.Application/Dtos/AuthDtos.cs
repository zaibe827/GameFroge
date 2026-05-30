using System.ComponentModel.DataAnnotations;

namespace GameStore.Application.Dtos;

public record RegisterDto(
    [Required][StringLength(50, MinimumLength = 3)] string Username,
    [Required][EmailAddress] string Email,
    [Required][StringLength(100, MinimumLength = 6)] string Password);

public record LoginDto(
    [Required] string Username,
    [Required] string Password);

public record AuthResponseDto(
    string Token,
    string Username,
    string Email,
    string Role,
    DateTime ExpiresAt);
