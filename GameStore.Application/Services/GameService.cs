using GameStore.Application.Common;
using GameStore.Application.Dtos;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;

namespace GameStore.Application.Services;

public class GameService(IGameRepository gameRepository) : IGameService
{
    public async Task<PagedResult<GameSummaryDto>> GetGamesAsync(
        GameQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        var result = await gameRepository.GetPagedAsync(query, cancellationToken);

        var items = result.Items.Select(MapToSummary).ToList();
        return new PagedResult<GameSummaryDto>(
            items,
            result.Page,
            result.PageSize,
            result.TotalCount,
            result.TotalPages);
    }

    public async Task<GameDetailsDto?> GetGameByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var game = await gameRepository.GetByIdAsync(id, cancellationToken);
        return game is null ? null : MapToDetails(game);
    }

    public async Task<GameDetailsDto> CreateGameAsync(CreateGameDto dto, CancellationToken cancellationToken = default)
    {
        if (!await gameRepository.GenreExistsAsync(dto.GenreId, cancellationToken))
            throw new InvalidOperationException($"Genre with id {dto.GenreId} was not found.");

        var game = new Game
        {
            Name = dto.Name,
            GenreId = dto.GenreId,
            Price = dto.Price,
            ReleaseDate = dto.ReleaseDate
        };

        var created = await gameRepository.AddAsync(game, cancellationToken);
        return MapToDetails(created);
    }

    public async Task<bool> UpdateGameAsync(int id, UpdateGameDto dto, CancellationToken cancellationToken = default)
    {
        var game = await gameRepository.GetByIdAsync(id, cancellationToken);
        if (game is null) return false;

        if (!await gameRepository.GenreExistsAsync(dto.GenreId, cancellationToken))
            throw new InvalidOperationException($"Genre with id {dto.GenreId} was not found.");

        game.Name = dto.Name;
        game.GenreId = dto.GenreId;
        game.Price = dto.Price;
        game.ReleaseDate = dto.ReleaseDate;

        await gameRepository.UpdateAsync(game, cancellationToken);
        return true;
    }

    public Task<bool> DeleteGameAsync(int id, CancellationToken cancellationToken = default) =>
        gameRepository.DeleteAsync(id, cancellationToken);

    private static GameSummaryDto MapToSummary(Game game) =>
        new(game.Id, game.Name, game.Genre?.Name ?? "Unknown", game.Price, game.ReleaseDate);

    private static GameDetailsDto MapToDetails(Game game) =>
        new(game.Id, game.Name, game.GenreId, game.Genre?.Name ?? "Unknown", game.Price, game.ReleaseDate);
}
