using Microsoft.EntityFrameworkCore;
using Web_Server_Application_Final_Project.Models;

namespace Web_Server_Application_Final_Project.Data;

public class SomaDbContext(DbContextOptions<SomaDbContext> options) : DbContext(options)
{
    public DbSet<GameEntry> Games => Set<GameEntry>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genre>(entity =>
        {
            entity.Property(genre => genre.Name).HasMaxLength(60).IsRequired();
            entity.HasIndex(genre => genre.Name).IsUnique();
            entity.HasData(
                new Genre { Id = 1, Name = "Action roguelike" },
                new Genre { Id = 2, Name = "Metroidvania" },
                new Genre { Id = 3, Name = "Sandbox" },
                new Genre { Id = 4, Name = "Tactical shooter" },
                new Genre { Id = 5, Name = "Action RPG" },
                new Genre { Id = 6, Name = "Narrative adventure" },
                new Genre { Id = 7, Name = "Sports" },
                new Genre { Id = 8, Name = "Other" });
        });

        modelBuilder.Entity<GameEntry>(entity =>
        {
            entity.Property(game => game.Title).HasMaxLength(100).IsRequired();
            entity.Property(game => game.Description).HasMaxLength(500).IsRequired();
            entity.HasOne(game => game.Genre)
                .WithMany(genre => genre.Games)
                .HasForeignKey(game => game.GenreId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasData(
                new GameEntry
                {
                    Id = 1,
                    Title = "Hades",
                    GenreId = 1,
                    Description = "An action roguelike inspired by Greek mythology."
                },
                new GameEntry
                {
                    Id = 2,
                    Title = "Hollow Knight: Silksong",
                    GenreId = 2,
                    Description = "An action-adventure game set in a hand-drawn world."
                },
                new GameEntry
                {
                    Id = 3,
                    Title = "Minecraft",
                    GenreId = 3,
                    Description = "A sandbox game focused on building, exploration, and survival."
                },
                new GameEntry
                {
                    Id = 4,
                    Title = "VALORANT",
                    GenreId = 4,
                    Description = "A team-based tactical shooter featuring agents with unique abilities."
                },
                new GameEntry
                {
                    Id = 5,
                    Title = "Cyberpunk 2077",
                    GenreId = 5,
                    Description = "An open-world role-playing game set in Night City."
                },
                new GameEntry
                {
                    Id = 6,
                    Title = "Until Then",
                    GenreId = 6,
                    Description = "A story-driven adventure following a group of high school friends."
                },
                new GameEntry
                {
                    Id = 7,
                    Title = "Hollow Knight",
                    GenreId = 2,
                    Description = "An exploration-focused action-adventure set in Hallownest."
                },
                new GameEntry
                {
                    Id = 8,
                    Title = "Rocket League",
                    GenreId = 7,
                    Description = "A competitive sports game combining soccer and rocket-powered cars."
                });
        });
    }
}
