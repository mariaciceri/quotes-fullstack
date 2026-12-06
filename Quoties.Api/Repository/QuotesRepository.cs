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

    public Task<List<Mood>> GetMoodsAsync()
    {
        return context.Moods
            .AsNoTracking()
            .ToListAsync();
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
