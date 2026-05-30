using GameStore.Domain.Entities;

namespace GameStore.Application.Interfaces;

public interface IGenreRepository
{
    Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Genre?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Genre> AddAsync(Genre genre, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default);
}
