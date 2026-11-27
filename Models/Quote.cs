using System.ComponentModel.DataAnnotations;

namespace QuotesProject.Models;

public class Quote
{
    [Key]
    public int Id { get; set; }
    
    public required string Content { get; set; }

    public string? Author { get; set; } = "Unknown";
}