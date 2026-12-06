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

    public Task<Author?> FindAuthorByNameAsync(string name)
    {
        return context.Authors.FirstOrDefaultAsync(a => a.Name == name);
    }

    public async Task<Quote> CreateAsync(Quote quote)
    {
        context.Quotes.Add(quote);
        await context.SaveChangesAsync();
        return quote;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var quote = await context.Quotes.FindAsync(id);
        if (quote is null) return false;

        context.Quotes.Remove(quote);
        await context.SaveChangesAsync();
        return true;
    }
}
