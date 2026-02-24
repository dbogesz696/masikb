using GameStore.Data;
using GameStore.DTOS;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Endpoints;

public static class idopontokEndpoints
{
    const string GetidopontokEndpointName = "Getidopontok"; 
    public static RouteGroupBuilder MapidopontokEndpoints(this WebApplication app)
    {
        //Get /games
        var group = app.MapGroup("games").WithParameterValidation();

        group.MapGet("/", async (massagesContext dbContext) =>
         await dbContext.idopont.Include(idopont => idopont.Genre)
                        .Select(idopont => idopont.ToGameSummaryDto())
                        .AsNoTracking().ToListAsync());
          
        // Get /games/1
        group.MapGet("/{id}", async (int id, massagesContext dbContext) =>
        {
            idopontok? idopontok = await dbContext.idopont.FindAsync(id);

            return idopontok is null ? Results.NotFound() : Results.Ok(idopontok.ToidopontokDetailsDto());
        });
        
         //Post /games
        group.MapPost("/", async (creategameDto newidopont, massagesContext dbContext) =>
        {
        Game idopont = newidopont.ToEntity();
           
        dbContext.idopont.Add(game);
        await dbContext.SaveChangesAsync();
            
        return Results.CreatedAtRoute(GetidopontokEndpointName, new { id = game.Id }, game.ToGameDetailsDto());
        });

        // Put /games/1
        group.MapPut("/{id}", async (int id, UpdateIdopontokDto updatedGame, massagesContext dbContex) =>
        {
            var existingidopnt = await dbContex.idopont.FindAsync(id);
            if (existingidopnt is null)
            {
                return Results.NotFound();
            }

            dbContex.Entry(existingidopnt).CurrentValues.SetValues(UpdateIdopontokDto.ToEntity(id));
            await dbContex.SaveChangesAsync();
            return Results.NoContent();
        });

        // Delete /games/1

        group.MapDelete("/{id}", async (int id,GameStoreContext dbContex) =>
        {
           await dbContex.idopont.Where(game => game.Id == id).ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return group;
    }
}
