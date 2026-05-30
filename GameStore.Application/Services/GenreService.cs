using GameStore.Application.Dtos;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace GameStore.Application.Services;

public class GenreService(
    IGenreRepository genreRepository,
    IMemoryCache memoryCache) : IGenreService
{
    private const string AllGenresCacheKey = "genres:all";

    public async Task<IReadOnlyList<GenreDto>> GetAllGenresAsync(CancellationToken cancellationToken = default)
    {
        if (memoryCache.TryGetValue(AllGenresCacheKey, out IReadOnlyList<GenreDto>? cached) && cached is not null)
            return cached;

        var genres = await genreRepository.GetAllAsync(cancellationToken);
        var dtos = genres.Select(g => new GenreDto(g.Id, g.Name)).ToList();

        memoryCache.Set(AllGenresCacheKey, dtos, TimeSpan.FromMinutes(10));
        return dtos;
    }

    public async Task<GenreDto?> GetGenreByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var genre = await genreRepository.GetByIdAsync(id, cancellationToken);
        return genre is null ? null : new GenreDto(genre.Id, genre.Name);
    }

    public async Task<GenreDto> CreateGenreAsync(CreateGenreDto dto, CancellationToken cancellationToken = default)
    {
        if (await genreRepository.ExistsByNameAsync(dto.Name, cancellationToken))
            throw new InvalidOperationException($"Genre '{dto.Name}' already exists.");

        var genre = new Genre { Name = dto.Name.Trim() };
        var created = await genreRepository.AddAsync(genre, cancellationToken);
        memoryCache.Remove(AllGenresCacheKey);

        return new GenreDto(created.Id, created.Name);
    }
}
