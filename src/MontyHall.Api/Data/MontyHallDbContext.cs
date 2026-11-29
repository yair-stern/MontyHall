using Microsoft.EntityFrameworkCore;

namespace MontyHall.Api.Data;

/// <summary>EF Core entry point to the SQLite database.</summary>
public class MontyHallDbContext(DbContextOptions<MontyHallDbContext> options) : DbContext(options)
{
    public DbSet<GameRecord> Games => Set<GameRecord>();
}
