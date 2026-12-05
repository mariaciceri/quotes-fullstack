using System.ComponentModel.DataAnnotations;

namespace QuotesProject.Models;

public record CreateQuoteDto(
    [Required, MinLength(2)] string Content,
    string Author = "Unknown"
);