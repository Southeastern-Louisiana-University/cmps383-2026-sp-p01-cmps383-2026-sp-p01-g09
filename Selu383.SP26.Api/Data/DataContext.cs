using Microsoft.EntityFrameworkCore;
using Selu383.SP26.Api.Entities;

namespace Selu383.SP26.Api.Data;


    public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }

    public DbSet<Location> Locations => Set<Location>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "My House", Address = "100 Main St", TableCount = 12 },
            new Location { Id = 2, Name = "That House", Address = "200 Oak Ave", TableCount = 8 },
            new Location { Id = 3, Name = "Your Moms House", Address = "300 Pine Rd", TableCount = 16 }
        );
    }
}