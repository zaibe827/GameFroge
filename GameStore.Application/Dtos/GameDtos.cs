using System.ComponentModel.DataAnnotations;

namespace GameStore.Application.Dtos;

public record GameSummaryDto(
    int Id,
    string Name,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate);

public record GameDetailsDto(
    int Id,
    string Name,
    int GenreId,
    string Genre,
    decimal Price,
    DateOnly ReleaseDate);

public record CreateGameDto(
    [Required][StringLength(50)] string Name,
    [Range(1, int.MaxValue)] int GenreId,
    [Range(0.01, 9999)] decimal Price,
    [Required] DateOnly ReleaseDate);

public record UpdateGameDto(
    [Required][StringLength(50)] string Name,
    [Range(1, int.MaxValue)] int GenreId,
    [Range(0.01, 9999)] decimal Price,
    [Required] DateOnly ReleaseDate);
