using QuotesProject.Data.Seed;
using QuotesProject.Models;

namespace Quoties.Tests.Quoties.Tests;

[Collection("Database")]
public class QuotesRepositoryTests(DatabaseFixture fixture)
{
    [Fact]
    public async Task GetQuote_ReturnsTheQuoteWithItsAuthorAndMood()
    {
        using var context = fixture.CreateContext();
        var repository = new QuotesProject.Data.QuotesRepository(context);

        var quote = await repository.GetQuoteAsync(1);

        Assert.NotNull(quote);
        Assert.Equal("Homer Simpson", quote.Author.Name);
        Assert.NotNull(quote.Mood);
        Assert.Equal("Mondayish", quote.Mood.MoodType);
    }

    [Fact]
    public async Task GetQuoteIds_WithoutMood_ReturnsAllSeededQuotes()
    {
        using var context = fixture.CreateContext();
        var repository = new QuotesProject.Data.QuotesRepository(context);

        var ids = await repository.GetQuoteIdsAsync(null);

        Assert.Equal(QuoteSeed.All.Length, ids.Count);
    }
    [Fact]
    public async Task CreateAsync_SavesTheQuoteWithItsAuthor()
    {
        using var context = fixture.CreateContext();
        using var tx = await context.Database.BeginTransactionAsync();
        var repository = new QuotesProject.Data.QuotesRepository(context);

        var created = await repository.CreateAsync(new Quote
        {
            Text = "Test quote",
            MoodId = 2,
            Author = new Author { Name = "Test Author" }
        });

        context.ChangeTracker.Clear();
        var saved = await repository.GetQuoteAsync(created.Id);

        Assert.NotNull(saved);
        Assert.Equal("Test quote", saved.Text);
        Assert.Equal("Test Author", saved.Author.Name);
        Assert.Equal(2, saved.MoodId);
    }
}