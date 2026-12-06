using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace QuotesProject.Models;

[Index(nameof(Name), IsUnique = true)]
public class Author
{
    public int Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; }
    public List<Quote> Quotes { get; set; } = [];
}