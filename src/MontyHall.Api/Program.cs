using Microsoft.EntityFrameworkCore;
using MontyHall.Api.Data;
using MontyHall.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Built-in OpenAPI document, served at /openapi/v1.json.
builder.Services.AddOpenApi();

// SQLite database through EF Core. The connection string is in appsettings.json.
builder.Services.AddDbContext<MontyHallDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MontyHall")));

var app = builder.Build();

// On startup: create the database if it does not exist,
// and make sure there is one open game waiting for the player.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MontyHallDbContext>();
    db.Database.EnsureCreated();

    if (!db.Games.Any(g => g.Won == null))
    {
        db.Games.Add(new GameRecord { CarDoor = Game.Start(Random.Shared).CarDoor });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // Swagger UI at /swagger, reading the built-in OpenAPI document.
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "MontyHall API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
