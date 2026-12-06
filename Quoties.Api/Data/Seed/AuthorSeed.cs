using QuotesProject.Models;

namespace QuotesProject.Data.Seed;

public static class AuthorSeed
{
    private static Author A(int id, string name) => new() { Id = id, Name = name };

    public static readonly Author[] All =
    [
        A(1, "Homer Simpson"),
        A(2, "Dwight Schrute"),
        A(3, "Margaret Mead"),
        A(4, "W. C. Fields"),
        A(5, "Ashleigh Brilliant"),
        A(6, "Unknown"),
        A(7, "Terry Pratchett"),
        A(8, "Charles M. Schulz"),
        A(9, "Cassern S. Goto"),
        A(10, "Marion G. Harmon"),
        A(11, "David Letterman"),
        A(12, "Anonymous"),
        A(13, "Bette Midler"),
        A(14, "Winnie the Pooh"),
        A(15, "Robert Frost"),
        A(16, "Justin Sewell"),
        A(17, "Some Guy"),
        A(18, "Westley (The Princess Bride)"),
        A(19, "Red (The Shawshank Redemption)"),
        A(20, "Marvin the Paranoid Android"),
        A(21, "Phil Connors"),
        A(22, "Private Hudson"),
        A(23, "Roy Batty"),
        A(24, "Syndrome (The Incredibles)"),
        A(25, "Forrest Gump"),
        A(26, "C-3PO"),
        A(27, "Dante Hicks (Clerks)"),
        A(28, "Albert Einstein"),
        // made-up authors for the new quotes
        A(29, "Gloria Gloomfield"),
        A(30, "Barnaby Bleak"),
        A(31, "Dr. Ignatius Meh"),
        A(32, "Aunt Mildred"),
        A(33, "Chad from Accounting"),
        A(34, "Professor Doubtworth"),
    ];
}