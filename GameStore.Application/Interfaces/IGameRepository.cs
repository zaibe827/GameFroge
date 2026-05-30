using GameStore.Application.Common;
using GameStore.Application.Dtos;
using GameStore.Domain.Entities;

namespace GameStore.Application.Interfaces;

public interface IGameRepository
{
    Task<PagedResult<Game>> GetPagedAsync(GameQueryParameters query, CancellationToken cancellationToken = default);
    Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Game> AddAsync(Game game, CancellationToken cancellationToken = default);
    Task UpdateAsync(Game game, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> GenreExistsAsync(int genreId, CancellationToken cancellationToken = default);
}
