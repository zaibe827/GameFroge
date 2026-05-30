using GameStore.Application.Common;
using GameStore.Application.Dtos;
using GameStore.Application.Interfaces;

namespace GameStore.API.Endpoints;

public static class GameEndpoints
{
    private const string GetGameEndpointName = "GetGame";

    public static void MapGameEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/games")
            .WithTags("Games");

        group.MapGet("/", async (
            [AsParameters] GameQueryParameters query,
            IGameService gameService,
            CancellationToken cancellationToken) =>
        {
            var result = await gameService.GetGamesAsync(query, cancellationToken);
            return Results.Ok(result);
        })
        .WithName("GetGames")
        .WithSummary("Get paginated games with filtering and sorting");

        group.MapGet("/{id:int}", async (
            int id,
            IGameService gameService,
            CancellationToken cancellationToken) =>
        {
            var game = await gameService.GetGameByIdAsync(id, cancellationToken);
            return game is not null ? Results.Ok(game) : Results.NotFound();
        })
        .WithName(GetGameEndpointName)
        .WithSummary("Get game details by id");

        group.MapPost("/", async (
            CreateGameDto dto,
            IGameService gameService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var game = await gameService.CreateGameAsync(dto, cancellationToken);
                return Results.CreatedAtRoute(GetGameEndpointName, new { id = game.Id }, game);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Create a new game (Admin only)");

        group.MapPut("/{id:int}", async (
            int id,
            UpdateGameDto dto,
            IGameService gameService,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var updated = await gameService.UpdateGameAsync(id, dto, cancellationToken);
                return updated ? Results.NoContent() : Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { message = ex.Message });
            }
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Update an existing game (Admin only)");

        group.MapDelete("/{id:int}", async (
            int id,
            IGameService gameService,
            CancellationToken cancellationToken) =>
        {
            var deleted = await gameService.DeleteGameAsync(id, cancellationToken);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .RequireAuthorization("AdminOnly")
        .WithSummary("Delete a game (Admin only)");
    }
}
