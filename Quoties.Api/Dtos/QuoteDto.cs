namespace QuotesProject.Models;

public record QuoteDto(int Id, string Content, string Author, int? MoodId);