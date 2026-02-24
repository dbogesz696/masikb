using GameStore.Data;
using GameStore.DTOS;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Endpoints;

public static class massageEndpoints
{
    const string GetmassageEndpointsName = "Getmassages"; 
    public static RouteGroupBuilder MapmassageEndpoints(this WebApplication app)
    {
        //Get /games
        var group = app.MapGroup("games").WithParameterValidation();

        group.MapGet("/", async (massagesContext dbContext) =>
         await dbContext.Games.Include(game => game.Genre)
                        .Select(game => game.ToGameSummaryDto())
                        .AsNoTracking().ToListAsync());
          
        // Get /games/1
        group.MapGet("/{id}", async (int id, massagesContext dbContext) =>
        {
            idopontok? idopontok = await dbContext.Games.FindAsync(id);

            return idopontok is null ? Results.NotFound() : Results.Ok(idopontok.ToidopontokDetailsDto());
        });

        // Delete /games/1

        group.MapDelete("/{id}", async (int id,GameStoreContext dbContex) =>
        {
           await dbContex.Games.Where(game => game.Id == id).ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return group;
    }
}
