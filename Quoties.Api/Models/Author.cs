using Microsoft.EntityFrameworkCore;

namespace QuotesProject.Models;

[Index(nameof(Name), IsUnique = true)]
public class Author
{
    public int Id { get; set; }
    public string Name { get; set; }
}