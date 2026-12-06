using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuotesProject.Migrations
{
    /// <inheritdoc />
    public partial class AddStringLengthConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "Quotes",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Authors",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Homer Simpson" },
                    { 2, "Dwight Schrute" },
                    { 3, "Margaret Mead" },
                    { 4, "W. C. Fields" },
                    { 5, "Ashleigh Brilliant" },
                    { 6, "Unknown" },
                    { 7, "Terry Pratchett" },
                    { 8, "Charles M. Schulz" },
                    { 9, "Cassern S. Goto" },
                    { 10, "Marion G. Harmon" },
                    { 11, "David Letterman" },
                    { 12, "Anonymous" },
                    { 13, "Bette Midler" },
                    { 14, "Winnie the Pooh" },
                    { 15, "Robert Frost" },
                    { 16, "Justin Sewell" },
                    { 17, "Some Guy" },
                    { 18, "Westley (The Princess Bride)" },
                    { 19, "Red (The Shawshank Redemption)" },
                    { 20, "Marvin the Paranoid Android" },
                    { 21, "Phil Connors" },
                    { 22, "Private Hudson" },
                    { 23, "Roy Batty" },
                    { 24, "Syndrome (The Incredibles)" },
                    { 25, "Forrest Gump" },
                    { 26, "C-3PO" },
                    { 27, "Dante Hicks (Clerks)" },
                    { 28, "Albert Einstein" },
                    { 29, "Gloria Gloomfield" },
                    { 30, "Barnaby Bleak" },
                    { 31, "Dr. Ignatius Meh" },
                    { 32, "Aunt Mildred" },
                    { 33, "Chad from Accounting" },
                    { 34, "Professor Doubtworth" }
                });

            migrationBuilder.InsertData(
                table: "Moods",
                columns: new[] { "Id", "Description", "MoodType" },
                values: new object[,]
                {
                    { 1, "It is not Monday, but your soul is sure that it is.", "Mondayish" },
                    { 2, "Running at 3%. Please do not ask for anything.", "Low Battery" },
                    { 3, "Your brain has 47 tabs open, and one of them is playing music.", "Overthinking" },
                    { 4, "Nothing is wrong. Your gut just wants you to be ready.", "Mildly Doomed" },
                    { 5, "This is not a mood problem. This is a lunch problem.", "Needs Snacks" }
                });

            migrationBuilder.InsertData(
                table: "Quotes",
                columns: new[] { "Id", "AuthorId", "MoodId", "Text" },
                values: new object[,]
                {
                    { 1, 1, 1, "Trying is the first step toward failure." },
                    { 2, 2, 4, "Not everything is a lesson. Sometimes you just fail." },
                    { 3, 3, 3, "Always remember that you are absolutely unique. Just like everyone else." },
                    { 4, 4, 2, "If at first you don't succeed, try, try again. Then quit. No use being a damn fool about it." },
                    { 5, 5, 4, "It could be that your purpose in life is to serve as a warning to others." },
                    { 6, 6, 3, "Those who doubt your ability probably have a valid reason." },
                    { 7, 6, 5, "The best things in life are actually really expensive." },
                    { 8, 7, 3, "Just imagine how terrible it might have been if we'd been at all competent." },
                    { 9, 8, 1, "I've developed a new philosophy. I only dread one day at a time." },
                    { 10, 9, 4, "Hope is the first step on the road to disappointment." },
                    { 11, 10, 3, "Everything happens for a reason. Sometimes the reason is you're stupid and make bad decisions." },
                    { 12, 11, 2, "Everyone has a purpose in life. Perhaps yours is watching television." },
                    { 13, 12, 4, "Your life can't fall apart if you never had it together." },
                    { 14, 13, 3, "The worst part of success is trying to find someone who is happy for you." },
                    { 15, 6, 4, "Every dead body on Mt. Everest was once a highly motivated person, so… maybe calm down." },
                    { 16, 6, 3, "Just because someone accepts you as you are doesn't mean they've abandoned hope you'll improve." },
                    { 17, 6, 1, "If life doesn't break you today, don't worry. It will try again tomorrow." },
                    { 18, 14, 2, "People say nothing is impossible, but I do nothing every day." },
                    { 19, 15, 1, "By working faithfully eight hours a day you may eventually get to be boss and work twelve hours a day." },
                    { 20, 16, 3, "There are no stupid questions, but there are a LOT of inquisitive idiots." },
                    { 21, 6, 1, "People who say they'll give 110% don't understand how percentages work." },
                    { 22, 12, 4, "A thousand-mile journey starts with one step. Then again, so does falling in a ditch and breaking your neck." },
                    { 23, 12, 2, "Dream is the only way for you to escape the miserable reality of your life." },
                    { 24, 12, 2, "If at first you don't succeed, give up and try something else." },
                    { 25, 12, 4, "Always believe that something wonderful will probably never happen." },
                    { 26, 12, 3, "Always remember you're someone's reason to smile because you're a joke." },
                    { 27, 17, 2, "Dream big, set goals. Write goals on a nice paper and never look at them again." },
                    { 28, 18, 4, "Life is pain, Highness. Anyone who says differently is selling something." },
                    { 29, 18, 1, "Get used to disappointment." },
                    { 30, 19, 4, "Hope is a dangerous thing. Hope can drive a man insane." },
                    { 31, 20, 2, "Life? Don't talk to me about life." },
                    { 32, 6, 5, "If you never try anything new, you'll miss out on many of life's great disappointments." },
                    { 33, 21, 1, "What if there is no tomorrow? There wasn't one today." },
                    { 34, 22, 2, "Game over, man! Game over!" },
                    { 35, 23, 3, "All those moments will be lost in time, like tears in rain." },
                    { 36, 24, 3, "When everyone's super, no one will be." },
                    { 37, 25, 3, "Stupid is as stupid does." },
                    { 38, 26, 4, "We're doomed!" },
                    { 39, 27, 1, "You are not even supposed to be here today!" },
                    { 40, 28, 3, "Two things are infinite: the universe and human stupidity; and I'm not sure about the universe." },
                    { 41, 29, 2, "Your potential is limitless, which is unfortunate, because so is your procrastination." },
                    { 42, 30, 1, "Monday called. It said it is already tired of you too." },
                    { 43, 31, 3, "Follow your dreams. They know a shortcut, and they are not sharing it." },
                    { 44, 32, 3, "I would tell you to believe in yourself, but the evidence is not great." },
                    { 45, 33, 5, "Today's plan: nothing. Tomorrow's plan: the same, but with more snacks." },
                    { 46, 34, 1, "The early bird gets the worm. The late bird gets to sleep." },
                    { 47, 29, 4, "You are not behind in life. You are just taking the scenic route to nowhere." },
                    { 48, 30, 5, "Eat the cookie. The deadline will still be ruined afterwards." },
                    { 49, 31, 4, "Every cloud has a silver lining, and also a chance of rain on your weekend." },
                    { 50, 32, 3, "Think outside the box. Then notice that the box was where your keys were." },
                    { 51, 33, 2, "Be the change you want to see. Or just nap, the world will change without you." },
                    { 52, 34, 5, "Lunch is the only meeting that is always worth attending." },
                    { 53, 29, 4, "Success is just failure that went to a better school." },
                    { 54, 30, 2, "Your to-do list is not long. Your motivation is just short." },
                    { 55, 31, 3, "Calm down, nobody is thinking about you. They are too busy overthinking themselves." },
                    { 56, 32, 5, "A journey of a thousand miles begins with a snack for the road." },
                    { 57, 33, 1, "Mondays are proof that the universe has a sense of humor, and it is not on your side." },
                    { 58, 34, 4, "Do not worry about tomorrow. Today is already doing enough damage." },
                    { 59, 29, 3, "You have 47 unread messages and zero plans to open them." },
                    { 60, 30, 5, "Dinner is the only plot twist I still look forward to." },
                    { 61, 31, 2, "Your battery is at 3%, and the charger is, of course, in the other room." },
                    { 62, 32, 4, "Do not panic. Panic takes energy, and you are saving yours for later worrying." },
                    { 63, 33, 4, "The sky is the limit, and it looks like rain." },
                    { 64, 34, 1, "If Monday were a person, it would still be late." },
                    { 65, 29, 2, "Sleep is just a short rehearsal for how little you will get tomorrow." }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Quotes",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Moods",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Moods",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Moods",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Moods",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Moods",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.AlterColumn<string>(
                name: "Text",
                table: "Quotes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Authors",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
