namespace QuotesProject.Models;

public class QuoteEntity
{
    public int Id { get; set; }
    public required string Quote { get; set; }
    public string Author { get; set; } = "Unknown";
}