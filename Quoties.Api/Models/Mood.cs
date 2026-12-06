namespace QuotesProject.Models;

public class Mood
{
    public int Id { get; set; }
    public string MoodType { get; set; }
    public string Description { get; set; }
    public List<Quote> Quotes { get; set; } = [];
}