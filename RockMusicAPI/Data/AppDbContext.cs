using Microsoft.EntityFrameworkCore;
using RockMusicAPI.Models;

namespace RockMusicAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Band> Bands { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Band>().HasData(
                new Band { Id = 1, Name = "Led Zeppelin", Genre = "Classic Rock", FormedYear = 1968, Country = "UK", IsActive = false },
                new Band { Id = 2, Name = "Metallica", Genre = "Heavy Metal", FormedYear = 1981, Country = "USA", IsActive = true },
                new Band { Id = 3, Name = "Black Sabbath", Genre = "Heavy Metal", FormedYear = 1968, Country = "UK", IsActive = false },
                new Band { Id = 4, Name = "Nirvana", Genre = "Grunge", FormedYear = 1987, Country = "USA", IsActive = false },
                new Band { Id = 5, Name = "AC/DC", Genre = "Hard Rock", FormedYear = 1973, Country = "Australia", IsActive = true },
                new Band { Id = 6, Name = "The Rolling Stones", Genre = "Rock", FormedYear = 1962, Country = "UK", IsActive = true },
                new Band { Id = 7, Name = "Pink Floyd", Genre = "Progressive Rock", FormedYear = 1965, Country = "UK", IsActive = false },
                new Band { Id = 8, Name = "Queen", Genre = "Rock", FormedYear = 1970, Country = "UK", IsActive = true },
                new Band { Id = 9, Name = "Guns N' Roses", Genre = "Hard Rock", FormedYear = 1985, Country = "USA", IsActive = true },
                new Band { Id = 10, Name = "Radiohead", Genre = "Alternative Rock", FormedYear = 1985, Country = "UK", IsActive = true },
                new Band { Id = 11, Name = "The Who", Genre = "Classic Rock", FormedYear = 1964, Country = "UK", IsActive = true },
                new Band { Id = 12, Name = "Pearl Jam", Genre = "Grunge", FormedYear = 1990, Country = "USA", IsActive = true },
                new Band { Id = 13, Name = "Iron Maiden", Genre = "Heavy Metal", FormedYear = 1975, Country = "UK", IsActive = true },
                new Band { Id = 14, Name = "The Doors", Genre = "Psychedelic Rock", FormedYear = 1965, Country = "USA", IsActive = false },
                new Band { Id = 15, Name = "Foo Fighters", Genre = "Alternative Rock", FormedYear = 1994, Country = "USA", IsActive = true },
                new Band { Id = 16, Name = "Fleetwood Mac", Genre = "Soft Rock", FormedYear = 1967, Country = "UK", IsActive = false },
                new Band { Id = 17, Name = "Deep Purple", Genre = "Hard Rock", FormedYear = 1968, Country = "UK", IsActive = true },
                new Band { Id = 18, Name = "Arctic Monkeys", Genre = "Indie Rock", FormedYear = 2002, Country = "UK", IsActive = true },
                new Band { Id = 19, Name = "Soundgarden", Genre = "Grunge", FormedYear = 1984, Country = "USA", IsActive = false },
                new Band { Id = 20, Name = "The Clash", Genre = "Punk Rock", FormedYear = 1976, Country = "UK", IsActive = false },
                new Band { Id = 21, Name = "Linkin Park", Genre = "Nu Metal", FormedYear = 1996, Country = "USA", IsActive = true },
                new Band { Id = 22, Name = "Rush", Genre = "Progressive Rock", FormedYear = 1968, Country = "Canada", IsActive = false },
                new Band { Id = 23, Name = "The Cure", Genre = "Gothic Rock", FormedYear = 1978, Country = "UK", IsActive = true },
                new Band { Id = 24, Name = "Van Halen", Genre = "Hard Rock", FormedYear = 1972, Country = "USA", IsActive = false },
                new Band { Id = 25, Name = "Red Hot Chili Peppers", Genre = "Funk Rock", FormedYear = 1983, Country = "USA", IsActive = true }
            );
        }
    }
}