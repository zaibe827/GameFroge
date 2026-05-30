using System.ComponentModel.DataAnnotations;

namespace GameStore.API.Dtos;

public record CreateGameDto
(
[Required] [StringLength(10)]string Name,
[Range(1, 60)] int GenreId,
[Required] [Range(1,100)] decimal Price,
[Required] DateOnly ReleaseDate

);
