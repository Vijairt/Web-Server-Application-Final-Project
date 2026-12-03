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
                    Title = "Hades",
                    Genre = "Action roguelike",
                    Platform = "Not specified",
                    Description = "An action roguelike inspired by Greek mythology."
                },
                new GameEntry
                {
                    Id = 2,
                    Title = "Hollow Knight: Silksong",
                    Genre = "Metroidvania / action-adventure",
                    Platform = "Not specified",
                    Description = "An action-adventure game set in a hand-drawn world."
                },
                new GameEntry
                {
                    Id = 3,
                    Title = "Minecraft",
                    Genre = "Sandbox / survival",
                    Platform = "Not specified",
                    Description = "A sandbox game focused on building, exploration, and survival."
                },
                new GameEntry
                {
                    Id = 4,
                    Title = "VALORANT",
                    Genre = "Tactical shooter",
                    Platform = "Not specified",
                    Description = "A team-based tactical shooter featuring agents with unique abilities."
                },
                new GameEntry
                {
                    Id = 5,
                    Title = "Cyberpunk 2077",
                    Genre = "Action role-playing",
                    Platform = "Not specified",
                    Description = "An open-world role-playing game set in Night City."
                },
                new GameEntry
                {
                    Id = 6,
                    Title = "Until Then",
                    Genre = "Narrative adventure",
                    Platform = "Not specified",
                    Description = "A story-driven adventure following a group of high school friends."
                },
                new GameEntry
                {
                    Id = 7,
                    Title = "Hollow Knight",
                    Genre = "Metroidvania / action-adventure",
                    Platform = "Not specified",
                    Description = "An exploration-focused action-adventure set in Hallownest."
                },
                new GameEntry
                {
                    Id = 8,
                    Title = "Rocket League",
                    Genre = "Sports / vehicular soccer",
                    Platform = "Not specified",
                    Description = "A competitive sports game combining soccer and rocket-powered cars."
                });
        });
    }
}
