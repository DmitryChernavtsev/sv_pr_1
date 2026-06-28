using Microsoft.EntityFrameworkCore;
using SatelliteDB.Models;

namespace SatelliteDB.Data;

public class AppDbContext : DbContext
{
    public DbSet<Satellite> Satellites { get; set; }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=satellites.db");
    }
}
