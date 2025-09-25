using Microsoft.EntityFrameworkCore;

namespace MyWeatherHub.Data
{
  public class MyWeatherContext : DbContext
  {
    public MyWeatherContext(DbContextOptions<MyWeatherContext> options)
        : base(options)
    {
    }

    public DbSet<Zone> FavoriteZones => Set<Zone>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Zone>()
          .HasKey(z => z.Key);
    }
  }
}
