using GameStore.API.Data;
using GameStore.API.Dtos;
using GameStore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.API.Endpoints;

public static class GameEndpoints
{
    const string GetGameEndpointName = "GetGame";

public static void MapGameEndpoints(this WebApplication app)
{
    var group = app.MapGroup("/games");

    //GET /game
    group.MapGet("/", async(GameStoreContext dbContext) => await  dbContext.Games
    .Include(game => game.Genre)
    .Select(game => new GameSummaryDto(
        game.Id,
        game.Name,
        game.Genre!.Name,
        game.Price,
        game.ReleaseDate
    ))
    .AsNoTracking()
    .ToListAsync()
    );

    //GET /game/Id
    group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
    {
        var games=await dbContext.Games.FindAsync(id);

         var game = games is not null ? new GameDetailsDto(
            games.Id,
            games.Name,
            games.GenreId,
            games.Price,
            games.ReleaseDate
        ) : null;

        // var game =games.FirstOrDefault(games => games.Id == id);

        return game is not null ? Results.Ok(game) : Results.NotFound();
    } ).WithName(GetGameEndpointName);

    //POST /game
    group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>
    {
        // if(string.IsNullOrEmpty(newGame.Name))
        // {
        //     return Results.BadRequest("Name is required");
        // }

        //manually adding the data to the list
        // GameDto game= new(
        //     games.Count + 1,
        //     newGame.Name,
        //     newGame.Genre,
        //     newGame.Price,
        //     newGame.ReleaseDate
        // );
        //     games.Add(game);

        //adding data to db 
        Game game=new()
        {
            Name=newGame.Name,
            GenreId=newGame.GenreId,
            Price=newGame.Price,
            ReleaseDate=newGame.ReleaseDate
        };
        dbContext.Games.Add(game);  //this line only asked ef core to start track that new game entity, but it is not yet added to the database
        await dbContext.SaveChangesAsync();  //this line will execute the sql command to insert the new game into the database

        GameDetailsDto gameDto = new(
            game.Id,
            game.Name,
            game.GenreId,
            game.Price,
            game.ReleaseDate
        );

            // Newly created resource: Route name - Uniquie Identifer - payload
            return Results.CreatedAtRoute(GetGameEndpointName, new{Id = gameDto.Id}, gameDto);
    });

    //PUT /game/Id
    group.MapPut("/{id}", async (int id, UpdateGameDto updateGameDto, GameStoreContext dbContext) =>
    {
        var existingGame = dbContext.Games.Find(id);
        if (existingGame is null) return Results.NotFound();

        existingGame.Name = updateGameDto.Name;
        existingGame.GenreId = updateGameDto.GenreId;
        existingGame.Price = updateGameDto.Price;
        existingGame.ReleaseDate = updateGameDto.ReleaseDate;   

        await dbContext.SaveChangesAsync();

        return Results.NoContent();
        
        // var index= games.FindIndex(games => games.Id ==id);
        // if(index == -1) return Results.NotFound();

        // games[game.Id] = new GameSummaryDto(
        //     id,
        //     updateGameDto.Name,
        //     updateGameDto.Genre,
        //     updateGameDto.Price,
        //     updateGameDto.ReleaseDate
        // );
        // return Results.Ok(games[index]);
    });

    //DELETE /game/Id
    group.MapDelete("/{id}",async (int id, GameStoreContext dbContext) =>
    {
        var existingGame = await dbContext.Games.FindAsync(id);
        if (existingGame is null) return Results.NotFound();

        await dbContext.Games.Where(game => game.Id == id).ExecuteDeleteAsync();

        // var index =games.FindIndex(games => games.Id == id);
        // if(index == -1) return Results.NotFound();
        // games.RemoveAt(index);

        return Results.NoContent();   
    });

}}
