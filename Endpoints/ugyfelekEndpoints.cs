using GameStore.Data;
using GameStore.DTOS;
using GameStore.Entities;
using GameStore.Mapping;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Endpoints;

public static class ugyfelekEndpoints
{
    const string GetugyfelekEndpointsName = "Getugyfelek"; 
    public static RouteGroupBuilder MapugyfelekEndpoints(this WebApplication app)
    {
        //Get /games
        var group = app.MapGroup("ugyfelek").WithParameterValidation();

        group.MapGet("/", async (massagesContext dbContext) =>
         await dbContext.ugyfelek.Select(ugyfelek => ugyfelek.ToUgyfelekDetailsDto())
                        .AsNoTracking().ToListAsync());
          
        // Get /games/1
        group.MapGet("/{id}", async (int id, massagesContext dbContext) =>
        {
            ugyfelek? ugyfelek = await dbContext.ugyfelek.FindAsync(id);

            return ugyfelek is null ? Results.NotFound() : Results.Ok(ugyfelek.ToUgyfelekDetailsDto);
        });
        
         //Post /games
        group.MapPost("/", async (CreateUgyfelekDto newugyfelek, massagesContext dbContext) =>
        {
        ugyfelek ugyfelek = newugyfelek.ToEntity();
           
        dbContext.ugyfelek.Add(ugyfelek);
        await dbContext.SaveChangesAsync();
            
        return Results.CreatedAtRoute(GetugyfelekEndpointsName, new { id = ugyfelek.id_ugyfelek }, ugyfelek.ToUgyfelekDetailsDto);
        });

        // Put /games/1
        group.MapPut("/{id}", async (int id, UpdateUgyfelekDto updatedugyfel, massagesContext dbContex) =>
        {
            var existingidopnt = await dbContex.ugyfelek.FindAsync(id);
            if (existingidopnt is null)
            {
                return Results.NotFound();
            }

            dbContex.Entry(existingidopnt).CurrentValues.SetValues(updatedugyfel.ToEntity(id));
            await dbContex.SaveChangesAsync();
            return Results.NoContent();
        });

        // Delete /games/1

        group.MapDelete("/{id}", async (int id,massagesContext dbContex) =>
        {
           await dbContex.ugyfelek.Where(ugyfelek => ugyfelek.id_ugyfelek == id).ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return group;
    }
}

