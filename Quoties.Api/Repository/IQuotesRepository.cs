using QuotesProject.Models;

namespace QuotesProject.Data;

public interface IQuotesRepository
{
    Task<List<int>> GetQuoteIdsAsync(int? moodId);
    Task<Quote?> GetQuoteAsync(int id);
    Task<List<Mood>> GetMoodsAsync();
    Task<Author?> FindAuthorByNameAsync(string name);
    Task<Quote> CreateAsync(Quote quote);
    Task<bool> DeleteAsync(int id);
}