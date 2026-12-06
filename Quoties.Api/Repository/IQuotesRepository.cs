using QuotesProject.Models;

namespace QuotesProject.Data;

public interface IQuotesRepository
{
    QuoteEntity? GetQuote(int id);
    Task<QuoteEntity> Create(QuoteEntity quote);
    Task<bool> Delete(int id);
    List<int> GetAllIds();
    Task<List<int>> GetQuoteIdsAsync(int? moodId);
    Task<Quote?> GetQuoteAsync(int id);
    Task<Quote> CreateAsync(Quote quote);
    Task<bool> DeleteAsync(int id);
}