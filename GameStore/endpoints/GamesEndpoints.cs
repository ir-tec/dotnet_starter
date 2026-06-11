using GameStore.data;
using GameStore.DTOs;
using GameStore.Services;
using Microsoft.EntityFrameworkCore;

public static class GamesEndpoints
{
    const string EndpointName = "GetGameById";

    public static void MapGamesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/games");

        // GET all games - using service
        group.MapGet("/", async (IGamesServices service) =>
        {
            var games = await service.GetAllGamesAsync();
            return Results.Ok(games);
        });

        // GET game by id - using service
        group.MapGet("/{id}", async (int id, IGamesServices service) =>
        {
            var game = await service.GetGameByIdAsync(id);
            return game is not null ? Results.Ok(game) : Results.NotFound();
        }).WithName(EndpointName);

        // POST create game - using service
        group.MapPost("/", async (GameDto newGame, IGamesServices service) =>
        {
            try
            {
                var createdGame = await service.CreateGameAsync(newGame);
                return Results.CreatedAtRoute(EndpointName, new { id = createdGame.Id }, createdGame);
            }
            catch (Exception ex)
            {
                return Results.Problem(ex.Message);
            }
        }).RequireAuthorization();

        // PUT update game - using service
        group.MapPut("/{id}", async (int id, GameDto updatedGame, IGamesServices service) =>
        {
            var result = await service.UpdateGameAsync(id, updatedGame);

            if (result is null)
                return Results.NotFound();

            return Results.NoContent();
        });

        // DELETE game - using service
        group.MapDelete("/{id}", async (int id, IGamesServices service) =>
        {
            var deleted = await service.DeleteGameAsync(id);

            if (!deleted)
                return Results.NotFound();

            return Results.NoContent();
        });

        // Bulk update endpoint stays the same (not in service)
        group.MapPut("/bulk/update-v-games", async (UpdateVGamesRequest request, GameStoreContext dbContext) =>
        {
            // This is a special case, can stay in endpoint or move to service
            using var transaction = await dbContext.Database.BeginTransactionAsync();
            try
            {
                var games = await dbContext.Games.Where(g => g.Name!.ToLower().StartsWith("v")).ToListAsync();
                if (!games.Any())
                    return Results.NotFound(new { Message = "No games starting with 'V' found" });

                foreach (var game in games)
                {
                    game.Name = request.Name;
                    game.GenreId = request.GenreId;
                    game.Price = request.Price;
                    game.ReleaseDate = request.ReleaseDate;
                }

                await dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                return Results.Ok(new { Message = $"{games.Count} games updated successfully" });
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }).RequireAuthorization(policy => policy.RequireRole("Admin"));
    }
}