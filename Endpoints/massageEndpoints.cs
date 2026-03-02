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
        var group = app.MapGroup("massage").WithParameterValidation();

        group.MapGet("/", async (massagesContext dbContext) =>
         await dbContext.massages.Select(massage => massage.ToMassagesDetailsDto())
                        .AsNoTracking().ToListAsync());
          
        // Get /games/1
        group.MapGet("/{id}", async (int id, massagesContext dbContext) =>
        {
            massages? massages = await dbContext.massages.FindAsync(id);

            return massages is null ? Results.NotFound() : Results.Ok(massages.ToMassagesDetailsDto);
        });

        // Delete /games/1

        group.MapDelete("/{id}", async (int id,massagesContext dbContex) =>
        {
           await dbContex.massages.Where(massage => massage.id_massage == id).ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return group;
    }
}
