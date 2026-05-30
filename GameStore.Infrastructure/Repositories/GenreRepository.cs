using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using GameStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class GenreRepository(GameStoreContext context) : IGenreRepository
{
    public async Task<IReadOnlyList<Genre>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await context.Genres
            .AsNoTracking()
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken);

    public async Task<Genre?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Genres
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

    public async Task<Genre> AddAsync(Genre genre, CancellationToken cancellationToken = default)
    {
        context.Genres.Add(genre);
        await context.SaveChangesAsync(cancellationToken);
        return genre;
    }

    public Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default) =>
        context.Genres.AnyAsync(g => g.Name.ToLower() == name.Trim().ToLower(), cancellationToken);
}
