using QuotesProject.Models;

namespace QuotesProject.Data;

public interface IQuotesRepository
{
    QuoteEntity? GetQuote(int id);
    Task<QuoteEntity> Create(Quote quote);
    Task Delete(int id);
}