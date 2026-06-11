using GameStore.data;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Endpoints;


public static class GenresEndpoints
{
    public static void MapGenresEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        group.MapGet("/", async (GameStoreContext dbContext) =>
        {
            var genres = await dbContext.Genres.AsNoTracking().ToListAsync();
            return genres.Select(g=>new { g.Id, g.Name });

        });


    }



}