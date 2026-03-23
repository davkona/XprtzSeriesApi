using Microsoft.EntityFrameworkCore;
using XprtzSeriesApi.Models;

namespace XprtzSeriesApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Show> Shows => Set<Show>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<ScraperMetaData> ScraperMetaDatas => Set<ScraperMetaData>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Show>()
            .HasMany(s => s.Genres)
            .WithMany(g => g.Shows)
            .UsingEntity(j => j.ToTable("ShowGenres"));

        modelBuilder.Entity<Genre>()
            .HasMany(g => g.Shows)
            .WithMany(s => s.Genres)
            .UsingEntity(j => j.ToTable("ShowGenres"));
    }
}