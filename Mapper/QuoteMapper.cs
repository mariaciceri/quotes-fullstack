using QuotesProject.Models;

namespace QuotesProject.Mapper;

public static class QuoteMapper
{
    public static Quote ToQuote(QuoteEntity q) => new(q.Id, q.Quote, q.Author);

    public static QuoteEntity ToEntity(Quote qe) => new()
    {
        Id = qe.Id,
        Quote = qe.Content,
        Author = qe.Author
    };

    public static QuoteEntity ToEntity(CreateQuoteDto dto) => new()
    {
        Quote = dto.Content,
        Author = dto.Author
    };
}