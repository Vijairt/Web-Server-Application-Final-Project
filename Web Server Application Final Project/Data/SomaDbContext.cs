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
                new Genre { Id = 8, Name = "Other" },
                new Genre { Id = 9, Name = "Action-adventure" });
        });

        modelBuilder.Entity<GameEntry>(entity =>
        {
            entity.Property(game => game.Title).HasMaxLength(100).IsRequired();
            entity.Property(game => game.Platform).HasMaxLength(100).HasDefaultValue("Not specified").IsRequired();
            entity.Property(game => game.Status).HasMaxLength(30).HasDefaultValue("Played").IsRequired();
            entity.Property(game => game.Review).HasMaxLength(500).IsRequired();
            entity.HasIndex(game => game.Title).IsUnique();
            entity.HasIndex(game => game.IsFeatured).IsUnique().HasFilter("[IsFeatured] = 1");
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Games_Rating",
                "[Rating] IS NULL OR ([Rating] >= 1 AND [Rating] <= 5)"));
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
                    Platform = "PC",
                    Status = "Completed",
                    Rating = 5,
                    Review = "Every run adds to the story, so even losing feels like progress."
                },
                new GameEntry
                {
                    Id = 2,
                    Title = "Hollow Knight: Silksong",
                    GenreId = 2,
                    Platform = "PC",
                    Status = "Played",
                    Rating = 5,
                    IsFeatured = true,
                    Review = "Beautiful, demanding, and full of secrets, with memorable art and music."
                },
                new GameEntry
                {
                    Id = 3,
                    Title = "Minecraft",
                    GenreId = 3,
                    Rating = 4,
                    Status = "Played",
                    Review = "A creative sandbox I return to whenever I want to build something."
                },
                new GameEntry
                {
                    Id = 4,
                    Title = "VALORANT",
                    GenreId = 4,
                    Platform = "PC",
                    Rating = 2,
                    Status = "Played",
                    Review = "Teamwork and tension in each round reward communication as much as aim."
                },
                new GameEntry
                {
                    Id = 5,
                    Title = "Cyberpunk 2077",
                    GenreId = 5,
                    Rating = 4,
                    Status = "Played",
                    Review = "An open-world story set in Night City with memorable characters and choices."
                },
                new GameEntry
                {
                    Id = 6,
                    Title = "Until Then",
                    GenreId = 6,
                    Rating = 4,
                    Status = "Played",
                    Review = "An emotional, narrative-focused story that stays with you after the credits."
                },
                new GameEntry
                {
                    Id = 7,
                    Title = "Hollow Knight",
                    GenreId = 2,
                    Rating = 4,
                    Status = "Played",
                    Review = "Atmospheric exploration and challenging bosses reward patience."
                },
                new GameEntry
                {
                    Id = 8,
                    Title = "Rocket League",
                    GenreId = 7,
                    Rating = 3,
                    Status = "Played",
                    Review = "Quick, energetic soccer with rocket-powered cars, fun with friends."
                },
                new GameEntry
                {
                    Id = 9,
                    Title = "The Legend of Zelda: Breath of the Wild",
                    GenreId = 9,
                    Rating = 4,
                    Status = "Currently playing",
                    Review = "Its open world and flexible mechanics make every session feel different."
                });
        });
    }
}
