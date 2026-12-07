using Microsoft.EntityFrameworkCore;
using QuotesProject.Models;

namespace QuotesProject.Data;

public class QuotesRepository(QuotesDbContext context) : IQuotesRepository
{
    private readonly QuotesDbContext _context = context;
    public Task<List<int>> GetQuoteIdsAsync(int? moodId)
    {
        return _context.Quotes
            .AsNoTracking()
            .Where(q => moodId == null || q.MoodId == moodId)
            .Select(q => q.Id)
            .ToListAsync();
    }

    public Task<Quote?> GetQuoteAsync(int id)
    {
        return _context.Quotes
            .Include(q => q.Author)
            .Include(q => q.Mood)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public Task<List<Mood>> GetMoodsAsync()
    {
        return _context.Moods
            .AsNoTracking()
            .ToListAsync();
    }

    public Task<Author?> FindAuthorByNameAsync(string name)
    {
        return _context.Authors.FirstOrDefaultAsync(a => a.Name == name);
    }

    public async Task<Quote> CreateAsync(Quote quote)
    {
        _context.Quotes.Add(quote);
        await _context.SaveChangesAsync();
        return quote;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var quote = await _context.Quotes.FindAsync(id);
        if (quote is null) return false;

        _context.Quotes.Remove(quote);
        await _context.SaveChangesAsync();
        return true;
    }
}
