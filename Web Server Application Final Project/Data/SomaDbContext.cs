using Microsoft.EntityFrameworkCore;
using Web_Server_Application_Final_Project.Models;

namespace Web_Server_Application_Final_Project.Data;

public class SomaDbContext(DbContextOptions<SomaDbContext> options) : DbContext(options)
{
    public DbSet<GameEntry> Games => Set<GameEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<GameEntry>(entity =>
        {
            entity.Property(game => game.Title).HasMaxLength(100).IsRequired();
            entity.Property(game => game.Genre).HasMaxLength(50).IsRequired();
            entity.Property(game => game.Platform).HasMaxLength(100).IsRequired();
            entity.Property(game => game.Description).HasMaxLength(500).IsRequired();
            entity.HasData(
                new GameEntry
                {
                    Id = 1,
                    Title = "Minecraft",
                    Genre = "Sandbox",
                    Platform = "PC and consoles",
                    Description = "Example entry: build, explore, and create in a block-based world."
                },
                new GameEntry
                {
                    Id = 2,
                    Title = "Stardew Valley",
                    Genre = "Simulation and role-playing",
                    Platform = "PC, consoles, and mobile",
                    Description = "Example entry: grow a farm, meet characters, and explore at your own pace."
                },
                new GameEntry
                {
                    Id = 3,
                    Title = "Forza Horizon 5",
                    Genre = "Racing",
                    Platform = "PC and Xbox",
                    Description = "Example entry: race and explore in an open-world driving game."
                });
        });
    }
}
