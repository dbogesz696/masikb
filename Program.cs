using GameStore.Data;
using GameStore.Endpoints;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddDbContext<massagesContext>(options =>
    options.UseMySql(connString, ServerVersion.AutoDetect(connString)));
var app = builder.Build();

app.MapidopontokEndpoints(); 
app.MapmassageEndpoints();
app.MapugyfelekEndpoints();


//await app.MigrateDbAsync();
app.Run();

