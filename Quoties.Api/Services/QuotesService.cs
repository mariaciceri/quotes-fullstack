using QuotesProject.Data;
using QuotesProject.Models;

namespace QuotesProject.Services;

public class QuotesService(IQuotesRepository repository) : IQuotesService
{
    public Task<List<int>> GetQuoteIdsAsync(int? moodId)
    {
        return repository.GetQuoteIdsAsync(moodId);
    }

    public Task<Quote?> GetQuoteAsync(int id)
    {
        return repository.GetQuoteAsync(id);
    }

    public Task<List<Mood>> GetMoodsAsync()
    {
        return repository.GetMoodsAsync();
    }

    public async Task<Quote> CreateAsync(string content, string author, int? moodId)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Trim().Length > 200)
        {
            throw new ArgumentException("The quote must be 1 to 200 characters.");
        }

        if (string.IsNullOrWhiteSpace(author) || author.Trim().Length > 50)
        {
            throw new ArgumentException("The name must be 1 to 50 characters.");
        }

        var name = author.Trim();
        var existingAuthor = await repository.FindAuthorByNameAsync(name);

        var quote = new Quote
        {
            Text = content.Trim(),
            MoodId = moodId,
            Author = existingAuthor ?? new Author { Name = name }
        };

        return await repository.CreateAsync(quote);
    }

    public Task<bool> DeleteAsync(int id)
    {
        return repository.DeleteAsync(id);
    }
}