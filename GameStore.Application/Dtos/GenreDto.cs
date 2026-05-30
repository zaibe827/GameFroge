namespace GameStore.Application.Dtos;

public record GenreDto(int Id, string Name);

public record CreateGenreDto(string Name);
