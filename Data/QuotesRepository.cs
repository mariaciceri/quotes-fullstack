using System.Text.Json;
using QuotesProject.Models;

namespace QuotesProject.Data;

public class QuotesRepository : IQuotesRepository
{
    private readonly string _path;
    private readonly List<QuoteEntity> _quotes;

    public QuotesRepository(IWebHostEnvironment env)
    {
        _path = Path.Combine(env.ContentRootPath, "Data", "quotes.json");
        var json = File.ReadAllText(_path);
        _quotes = JsonSerializer.Deserialize<List<QuoteEntity>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
    }

    public List<int> GetAllIds()
    {
        return _quotes.Select(x => x.Id).ToList();
    }
    
    public QuoteEntity GetQuote(int id)
    {
        var quote = _quotes.Find(x => x.Id == id);
        if (quote == null)
        {
            throw new KeyNotFoundException();
        }

        return quote;
    }

    public IEnumerable<Quote> GetAll()
    {
        throw new NotImplementedException();
    }

    public Quote Create()
    {
        throw new NotImplementedException();
    }

    public void Delete(int id)
    {
        throw new NotImplementedException();
    }
}
