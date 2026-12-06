using Microsoft.EntityFrameworkCore;
using QuotesProject.Data.Seed;
using QuotesProject.Models;

namespace QuotesProject.Data;

public class QuotesDbContext(DbContextOptions<QuotesDbContext> opts) : DbContext(opts)
{
    public DbSet<Quote> Quotes { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Mood> Moods { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Mood>().HasData(MoodSeed.All);
        modelBuilder.Entity<Author>().HasData(AuthorSeed.All);
        modelBuilder.Entity<Quote>().HasData(QuoteSeed.All);
    }
}