using QuotesProject.Data;
using QuotesProject.Models;

namespace Quoties.Tests.Quoties.Tests;

public class QuotesRepository : IQuotesRepository
{
    public Author? ExistingAuthor { get; set; }

    public Quote? CreatedQuote { get; private set; }

    public Task<List<int>> GetQuoteIdsAsync(int? moodId) => Task.FromResult(new List<int>());
    public Task<Quote?> GetQuoteAsync(int id) => Task.FromResult<Quote?>(null);
    public Task<List<Mood>> GetMoodsAsync() => Task.FromResult(new List<Mood>());
    public Task<Author?> FindAuthorByNameAsync(string name) => Task.FromResult(ExistingAuthor);
    public Task<bool> DeleteAsync(int id) => Task.FromResult(false);

    public Task<Quote> CreateAsync(Quote quote)
    {
        CreatedQuote = quote;
        return Task.FromResult(quote);
    }
}