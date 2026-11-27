using QuotesProject.Models;

namespace QuotesProject.Data;

public interface IQuotesRepository
{
    Quote GetQuote(int id);
    IEnumerable<Quote> GetAll();
    Quote Create();
    void Delete(int id);
}