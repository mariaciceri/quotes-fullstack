using Microsoft.EntityFrameworkCore;
using QuotesProject.Models;

namespace QuotesProject.Data;

public class QuotesRepository(QuotesDbContext context) : IQuotesRepository
{
    public Task<List<int>> GetQuoteIdsAsync(int? moodId)
    {
        return context.Quotes
            .AsNoTracking()
            .Where(q => moodId == null || q.MoodId == moodId)
            .Select(q => q.Id)
            .ToListAsync();
    }

    public Task<Quote?> GetQuoteAsync(int id)
    {
        return context.Quotes
            .Include(q => q.Author)
            .Include(q => q.Mood)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<QuoteEntity> Create(QuoteEntity quote)
    {
        quote.Id = _quotes.Count == 0 ? 1 : _quotes.Max(q => q.Id) + 1;
        _quotes.Add(quote);
        await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(_quotes, Options));
        
        return quote;
    }

    public async Task<bool> Delete(int id)
    {
        var quote = _quotes.Find(x => x.Id == id);
        if (quote == null) 
        {
            return false;
        }
        _quotes.Remove(quote);
        await File.WriteAllTextAsync(_path, JsonSerializer.Serialize(_quotes, Options));
        return true;
    }
    
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };
}
