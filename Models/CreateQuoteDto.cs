using System.ComponentModel.DataAnnotations;

namespace QuotesProject.Models;

public record CreateQuoteDto(
    [property: Required, MinLength(2)] string Content,
    string Author = "Unknown"
);