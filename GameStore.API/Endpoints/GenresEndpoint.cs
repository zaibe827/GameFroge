using GameStore.Application.Dtos;
using GameStore.Application.Interfaces;

namespace GameStore.API.Endpoints;

public static class GenreEndpoints
{
    public static void MapGenreEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/genres")
            .WithTags("Genres");

        group.MapGet("/", async (
            IGenreService genreService,
            CancellationToken cancellationToken) =>
        {
            var genres = await genreService.GetAllGenresAsync(cancellationToken);
            return Results.Ok(genres);
        })
        .WithName("GetGenres")
        .WithSummary("Get all genres (cached)");

        group.MapGet("/{id:int}", async (
            int id,
            IGenreService genreService,
            CancellationToken cancellationToken) =>
        {
            var genre = await genreService.GetGenreByIdAsync(id, cancellationToken);
            return genre is not null ? Results.Ok(genre) : Results.NotFound();
        })
        .WithName("GetGenre")
        .WithSummary("Get genre by id");

        group.MapPost("/", async (
            CreateGenreDto dto,
            IGenreService genreService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var genre = await genreService.CreateGenreAsync(dto, cancellationToken);
                return Results.Created($"/api/genres/{genre.Id}", genre);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Create a new genre (Admin only)");
    }
}
