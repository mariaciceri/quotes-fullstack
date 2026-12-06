using QuotesProject.Models;

namespace QuotesProject.Data.Seed;

public static class MoodSeed
{
    public static readonly Mood[] All =
    [
        new() { Id = 1, MoodType = "Mondayish", Description = "It is not Monday, but your soul is sure that it is." },
        new() { Id = 2, MoodType = "Low Battery", Description = "Running at 3%. Please do not ask for anything." },
        new() { Id = 3, MoodType = "Overthinking", Description = "Your brain has 47 tabs open, and one of them is playing music." },
        new() { Id = 4, MoodType = "Mildly Doomed", Description = "Nothing is wrong. Your gut just wants you to be ready." },
        new() { Id = 5, MoodType = "Needs Snacks", Description = "This is not a mood problem. This is a lunch problem." },
    ];
}