using QuotesProject.Models;

namespace QuotesProject.Data;

public interface IQuotesRepository
{
    QuoteEntity GetQuote(int id);
    QuoteEntity Create(Quote quote);
    void Delete(int id);
}