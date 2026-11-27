using System.Text.Json;
using QuotesProject.Mapper;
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
        _quotes = JsonSerializer.Deserialize<List<QuoteEntity>>(json, Options) ?? new();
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

    public async Task<QuoteEntity> Create(Quote quote)
    {
        QuoteEntity newQuote = QuoteMapper.ToEntity(quote);
        _quotes.Add(newQuote);
        await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(_quotes, Options));
        
        return newQuote;
    }

    public async Task Delete(int id)
    {
        var quote = _quotes.Find(x => x.Id == id);
        if (quote == null) 
        {
            throw new KeyNotFoundException();
        }
        _quotes.Remove(quote);
        File.WriteAllText(_path, JsonSerializer.Serialize(_quotes, Options));
    }
    
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };
}
