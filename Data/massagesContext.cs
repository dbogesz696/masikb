using GameStore.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data;

public class massagesContext(DbContextOptions<massagesContext> options) : DbContext(options)
{
    public DbSet<idopontok> idopontok => Set<idopontok>();
    public DbSet<massages> massages => Set<massages>();
    public DbSet<ugyfelek> ugyfelek => Set<ugyfelek>();
   
}
