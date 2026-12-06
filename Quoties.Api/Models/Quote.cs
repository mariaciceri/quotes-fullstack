using System.ComponentModel.DataAnnotations;

namespace QuotesProject.Models;

public class Quote
{
    public int Id { get; set; }
    [MaxLength(200)]
    public string Text { get; set; }
    public int AuthorId { get; set; }
    public Author Author { get; set; }
    public int? MoodId { get; set; }
    public Mood? Mood { get; set; }
}