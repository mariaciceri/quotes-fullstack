using QuotesProject.Models;

namespace QuotesProject.Data.Seed;

public static class QuoteSeed
{
    private static Quote Q(int id, string text, int authorId, int moodId) =>
        new() { Id = id, Text = text, AuthorId = authorId, MoodId = moodId };

    public static readonly Quote[] All =
    [
        // your original 40
        Q(1, "Trying is the first step toward failure.", 1, 1),
        Q(2, "Not everything is a lesson. Sometimes you just fail.", 2, 4),
        Q(3, "Always remember that you are absolutely unique. Just like everyone else.", 3, 3),
        Q(4, "If at first you don't succeed, try, try again. Then quit. No use being a damn fool about it.", 4, 2),
        Q(5, "It could be that your purpose in life is to serve as a warning to others.", 5, 4),
        Q(6, "Those who doubt your ability probably have a valid reason.", 6, 3),
        Q(7, "The best things in life are actually really expensive.", 6, 5),
        Q(8, "Just imagine how terrible it might have been if we'd been at all competent.", 7, 3),
        Q(9, "I've developed a new philosophy. I only dread one day at a time.", 8, 1),
        Q(10, "Hope is the first step on the road to disappointment.", 9, 4),
        Q(11, "Everything happens for a reason. Sometimes the reason is you're stupid and make bad decisions.", 10, 3),
        Q(12, "Everyone has a purpose in life. Perhaps yours is watching television.", 11, 2),
        Q(13, "Your life can't fall apart if you never had it together.", 12, 4),
        Q(14, "The worst part of success is trying to find someone who is happy for you.", 13, 3),
        Q(15, "Every dead body on Mt. Everest was once a highly motivated person, so… maybe calm down.", 6, 4),
        Q(16, "Just because someone accepts you as you are doesn't mean they've abandoned hope you'll improve.", 6, 3),
        Q(17, "If life doesn't break you today, don't worry. It will try again tomorrow.", 6, 1),
        Q(18, "People say nothing is impossible, but I do nothing every day.", 14, 2),
        Q(19, "By working faithfully eight hours a day you may eventually get to be boss and work twelve hours a day.", 15, 1),
        Q(20, "There are no stupid questions, but there are a LOT of inquisitive idiots.", 16, 3),
        Q(21, "People who say they'll give 110% don't understand how percentages work.", 6, 1),
        Q(22, "A thousand-mile journey starts with one step. Then again, so does falling in a ditch and breaking your neck.", 12, 4),
        Q(23, "Dream is the only way for you to escape the miserable reality of your life.", 12, 2),
        Q(24, "If at first you don't succeed, give up and try something else.", 12, 2),
        Q(25, "Always believe that something wonderful will probably never happen.", 12, 4),
        Q(26, "Always remember you're someone's reason to smile because you're a joke.", 12, 3),
        Q(27, "Dream big, set goals. Write goals on a nice paper and never look at them again.", 17, 2),
        Q(28, "Life is pain, Highness. Anyone who says differently is selling something.", 18, 4),
        Q(29, "Get used to disappointment.", 18, 1),
        Q(30, "Hope is a dangerous thing. Hope can drive a man insane.", 19, 4),
        Q(31, "Life? Don't talk to me about life.", 20, 2),
        Q(32, "If you never try anything new, you'll miss out on many of life's great disappointments.", 6, 5),
        Q(33, "What if there is no tomorrow? There wasn't one today.", 21, 1),
        Q(34, "Game over, man! Game over!", 22, 2),
        Q(35, "All those moments will be lost in time, like tears in rain.", 23, 3),
        Q(36, "When everyone's super, no one will be.", 24, 3),
        Q(37, "Stupid is as stupid does.", 25, 3),
        Q(38, "We're doomed!", 26, 4),
        Q(39, "You are not even supposed to be here today!", 27, 1),
        Q(40, "Two things are infinite: the universe and human stupidity; and I'm not sure about the universe.", 28, 3),

        // new quotes (written for this project)
        Q(41, "Your potential is limitless, which is unfortunate, because so is your procrastination.", 29, 2),
        Q(42, "Monday called. It said it is already tired of you too.", 30, 1),
        Q(43, "Follow your dreams. They know a shortcut, and they are not sharing it.", 31, 3),
        Q(44, "I would tell you to believe in yourself, but the evidence is not great.", 32, 3),
        Q(45, "Today's plan: nothing. Tomorrow's plan: the same, but with more snacks.", 33, 5),
        Q(46, "The early bird gets the worm. The late bird gets to sleep.", 34, 1),
        Q(47, "You are not behind in life. You are just taking the scenic route to nowhere.", 29, 4),
        Q(48, "Eat the cookie. The deadline will still be ruined afterwards.", 30, 5),
        Q(49, "Every cloud has a silver lining, and also a chance of rain on your weekend.", 31, 4),
        Q(50, "Think outside the box. Then notice that the box was where your keys were.", 32, 3),
        Q(51, "Be the change you want to see. Or just nap, the world will change without you.", 33, 2),
        Q(52, "Lunch is the only meeting that is always worth attending.", 34, 5),
        Q(53, "Success is just failure that went to a better school.", 29, 4),
        Q(54, "Your to-do list is not long. Your motivation is just short.", 30, 2),
        Q(55, "Calm down, nobody is thinking about you. They are too busy overthinking themselves.", 31, 3),
        Q(56, "A journey of a thousand miles begins with a snack for the road.", 32, 5),
        Q(57, "Mondays are proof that the universe has a sense of humor, and it is not on your side.", 33, 1),
        Q(58, "Do not worry about tomorrow. Today is already doing enough damage.", 34, 4),
        Q(59, "You have 47 unread messages and zero plans to open them.", 29, 3),
        Q(60, "Dinner is the only plot twist I still look forward to.", 30, 5),
        Q(61, "Your battery is at 3%, and the charger is, of course, in the other room.", 31, 2),
        Q(62, "Do not panic. Panic takes energy, and you are saving yours for later worrying.", 32, 4),
        Q(63, "The sky is the limit, and it looks like rain.", 33, 4),
        Q(64, "If Monday were a person, it would still be late.", 34, 1),
        Q(65, "Sleep is just a short rehearsal for how little you will get tomorrow.", 29, 2),
    ];
}