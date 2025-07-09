using CitiesManager.WebAPI.Model;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Metrics;
using System.Text.Json;

namespace CitiesManager.WebAPI.DatabaseContext
{
  public class ApplicationDbContext:DbContext
  {
    public ApplicationDbContext(DbContextOptions options):base(options)
    {
    }
    public ApplicationDbContext()
    {      
    }

    public virtual DbSet<City> Cities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      base.OnModelCreating(modelBuilder);

      string citiesJson = File.ReadAllText("cities.json");
      List<City>? cities = JsonSerializer.Deserialize<List<City>>(citiesJson);
      foreach (var city in cities)
      modelBuilder.Entity<City>().HasData(city);

    }
  }
}
