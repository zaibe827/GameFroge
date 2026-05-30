using GameStore.Application.Common;
using GameStore.Application.Dtos;

namespace GameStore.Application.Interfaces;

public interface IGameService
{
    Task<PagedResult<GameSummaryDto>> GetGamesAsync(GameQueryParameters query, CancellationToken cancellationToken = default);
    Task<GameDetailsDto?> GetGameByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<GameDetailsDto> CreateGameAsync(CreateGameDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateGameAsync(int id, UpdateGameDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteGameAsync(int id, CancellationToken cancellationToken = default);
}
