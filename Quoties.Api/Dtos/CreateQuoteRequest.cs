using System.ComponentModel.DataAnnotations;

namespace QuotesProject.Models;

public record CreateQuoteRequest(
    [Required, MinLength(1)] 
    string Content,
    int? MoodId,
    string Author = "Unknown"
);