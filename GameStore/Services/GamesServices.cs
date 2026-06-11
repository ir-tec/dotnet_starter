using GameStore.data;
using GameStore.DTOs;
using GameStore.models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Services;


public interface IGamesServices
{
    Task<IEnumerable<GameDto>> GetAllGamesAsync();
    Task<GameDto?> GetGameByIdAsync(int id);
    Task<Game> CreateGameAsync(GameDto gameDto);
    Task<Game?> UpdateGameAsync(int id, GameDto updatedGameDto);
    Task<bool> DeleteGameAsync(int id);
}



public class GamesServices : IGamesServices
{
    private readonly GameStoreContext _dbContext;

    public GamesServices(GameStoreContext dbContext)
    {
        _dbContext = dbContext;
    }

    // Get ALL games as DTOs
    public async Task<IEnumerable<GameDto>> GetAllGamesAsync()
    {
        var games = await _dbContext.Games
            .Include(g => g.Genre)
            .Select(g => new GameDto(
                g.Id,
                g.Name!,
                g.GenreId,
                g.Genre!.Name,
                g.Price,
                g.ReleaseDate
            ))
            .AsNoTracking()
            .ToListAsync();

        return games;
    }

    // Get ONE game as DTO
    public async Task<GameDto?> GetGameByIdAsync(int id)
    {
        var game = await _dbContext.Games
            .Include(g => g.Genre)
            .Where(g => g.Id == id)
            .Select(g => new GameDto(
                g.Id,
                g.Name!,
                g.GenreId,
                g.Genre!.Name,
                g.Price,
                g.ReleaseDate
            ))
            .FirstOrDefaultAsync();

        return game;
    }

    // Create a new game from DTO
    public async Task<Game> CreateGameAsync(GameDto gameDto)
    {
        var game = new Game
        {
            Name = gameDto.Name,
            GenreId = gameDto.GenreId,
            Price = gameDto.Price,
            ReleaseDate = gameDto.ReleaseDate
        };

        try
        {
            _dbContext.Games.Add(game);
            await _dbContext.SaveChangesAsync();
            return game;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to create game: {ex.Message}", ex);
        }
    }

    // Update a game using DTO
    public async Task<Game?> UpdateGameAsync(int id, GameDto updatedGameDto)
    {
        var existingGame = await _dbContext.Games.FindAsync(id);

        if (existingGame is null)
        {
            return null;
        }

        existingGame.Name = updatedGameDto.Name;
        existingGame.GenreId = updatedGameDto.GenreId;
        existingGame.Price = updatedGameDto.Price;
        existingGame.ReleaseDate = updatedGameDto.ReleaseDate;

        await _dbContext.SaveChangesAsync();

        return existingGame;
    }




    // Delete a game
    public async Task<bool> DeleteGameAsync(int id)
    {
        try
        {
            int deletedCount = await _dbContext.Games
                .Where(g => g.Id == id)
                .ExecuteDeleteAsync();

            return deletedCount > 0;
        }
        catch (Exception)
        {
            return false;
        }
    }
}