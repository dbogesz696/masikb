using GameStore.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data;

public class massagesContext(DbContextOptions<massagesContext> options) : DbContext(options)
{
    public DbSet<Idopontok> idopontok => Set<Idopontok>();
    public DbSet<Massages> massages => Set<Massages>();
    public DbSet<Ugyfelek> ugyfelek => Set<Ugyfelek>();
   
}
