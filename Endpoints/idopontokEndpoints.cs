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
        var group = app.MapGroup("idopont").WithParameterValidation();

        group.MapGet("/", async (massagesContext dbContext) =>
         await dbContext.idopontok.Select(idopont => idopont.ToIdopontokDetalsDto())
                        .AsNoTracking().ToListAsync());
          
        // Get /games/1
        group.MapGet("/{id}", async (int id, massagesContext dbContext) =>
        {
            idopontok? idopontok = await dbContext.idopontok.FindAsync(id);

            return idopontok is null ? Results.NotFound() : Results.Ok(idopontok.ToIdopontokDetalsDto());
        });
        
         //Post /games
        group.MapPost("/", async (CreateIdopontokDto newidopont, massagesContext dbContext) =>
        {
        idopontok idopont = newidopont.ToEntity();
           
        dbContext.idopontok.Add(idopont);
        await dbContext.SaveChangesAsync();
            
        return Results.CreatedAtRoute(GetidopontokEndpointName, new { id = idopont.id_idopontok }, idopont.ToIdopontokDetalsDto());
        });

        // Put /games/1
        group.MapPut("/{id}", async (int id, UpdateIdopontokDto updatedIdo, massagesContext dbContex) =>
        {
            var existingidopnt = await dbContex.idopontok.FindAsync(id);
            if (existingidopnt is null)
            {
                return Results.NotFound();
            }

            dbContex.Entry(existingidopnt).CurrentValues.SetValues(updatedIdo.ToEntity(id));
            await dbContex.SaveChangesAsync();
            return Results.NoContent();
        });

        // Delete /games/1

        group.MapDelete("/{id}", async (int id,massagesContext dbContex) =>
        {
           await dbContex.idopontok.Where(idopont => idopont.id_idopontok == id).ExecuteDeleteAsync();

            return Results.NoContent();
        });

        return group;
    }
}
