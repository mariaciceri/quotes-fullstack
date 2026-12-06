using QuotesProject.Models;

namespace QuotesProject.Mapper;

public static class QuoteMapper
{
    public static QuoteDto ToQuote(this Quote q) => 
        new(q.Id, q.Text, q.Author.Name, q.MoodId);
    
    public static MoodResponse ToResponse(this Mood m) =>
        new(m.Id, m.MoodType, m.Description);
}