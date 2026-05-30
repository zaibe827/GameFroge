using GameStore.Application.Common;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;
using GameStore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Infrastructure.Repositories;

public class GameRepository(GameStoreContext context) : IGameRepository
{
    public async Task<PagedResult<Game>> GetPagedAsync(
        GameQueryParameters query,
        CancellationToken cancellationToken = default)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 50);

        var gamesQuery = context.Games
            .Include(g => g.Genre)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            gamesQuery = gamesQuery.Where(g => g.Name.ToLower().Contains(search));
        }

        if (query.GenreId.HasValue)
            gamesQuery = gamesQuery.Where(g => g.GenreId == query.GenreId.Value);

        if (query.MinPrice.HasValue)
            gamesQuery = gamesQuery.Where(g => g.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            gamesQuery = gamesQuery.Where(g => g.Price <= query.MaxPrice.Value);

        gamesQuery = (query.SortBy.ToLower(), query.SortOrder.ToLower()) switch
        {
            ("price", "desc") => gamesQuery.OrderByDescending(g => g.Price),
            ("price", _) => gamesQuery.OrderBy(g => g.Price),
            ("releasedate", "desc") => gamesQuery.OrderByDescending(g => g.ReleaseDate),
            ("releasedate", _) => gamesQuery.OrderBy(g => g.ReleaseDate),
            ("name", "desc") => gamesQuery.OrderByDescending(g => g.Name),
            _ => gamesQuery.OrderBy(g => g.Name)
        };

        var totalCount = await gamesQuery.CountAsync(cancellationToken);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await gamesQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Game>(items, page, pageSize, totalCount, totalPages);
    }

    public async Task<Game?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await context.Games
            .Include(g => g.Genre)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);

    public async Task<Game> AddAsync(Game game, CancellationToken cancellationToken = default)
    {
        context.Games.Add(game);
        await context.SaveChangesAsync(cancellationToken);
        await context.Entry(game).Reference(g => g.Genre).LoadAsync(cancellationToken);
        return game;
    }

    public async Task UpdateAsync(Game game, CancellationToken cancellationToken = default)
    {
        context.Games.Update(game);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await context.Games
            .Where(g => g.Id == id)
            .ExecuteDeleteAsync(cancellationToken);
        return deleted > 0;
    }

    public Task<bool> GenreExistsAsync(int genreId, CancellationToken cancellationToken = default) =>
        context.Genres.AnyAsync(g => g.Id == genreId, cancellationToken);
}
