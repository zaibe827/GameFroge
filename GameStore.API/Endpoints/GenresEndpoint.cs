namespace GameStore.API.Endpoints;
using GameStore.API.Dtos;
using Microsoft.EntityFrameworkCore;
using GameStore.API.Data;

public static class GenresEndpoint
{
    public static void MapGenresEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        //GET /genres
        group.MapGet("/", async (GameStoreContext dbContext) => await dbContext.Genres .Select(genre => new GenreDto(
            genre.Id,
            genre.Name
        )).AsNoTracking().ToListAsync());

         //GET /genres/Id       
        group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
        {
            var genre = await dbContext.Genres.FindAsync(id);

            var genreDto = genre is not null ? new GenreDto(
                genre.Id,
                genre.Name
            ) : null;

            return genreDto is not null ? Results.Ok(genreDto) : Results.NotFound();
        } ).WithName("GetGenre");
    }
}
