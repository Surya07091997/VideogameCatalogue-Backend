using Microsoft.EntityFrameworkCore;
using VideoGames.Api.Models;

namespace VideoGames.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; } = null!;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opts) : base(opts) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Game>().HasData(
                new Game { Id = 1, Title = "The Witcher 3", Genre = "RPG", ReleaseDate = new DateTime(2015,5,19), Rating = 97, Platform = "PC" },
                new Game { Id = 2, Title = "Hollow Knight", Genre = "Metroidvania", ReleaseDate = new DateTime(2017,2,24), Rating = 90, Platform = "PC" }
            );
        }
    }
}
