using QuotesProject.Models;

namespace QuotesProject.Services;

public interface IQuotesService
{
    Task<List<int>> GetQuoteIdsAsync(int? moodId);
    Task<Quote?> GetQuoteAsync(int id);
    Task<List<Mood>> GetMoodsAsync();
    Task<Quote> CreateAsync(string content, string author, int? moodId);
    Task<bool> DeleteAsync(int id);
}