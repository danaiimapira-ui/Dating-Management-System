using System.Collections.Generic;

namespace DateConnect.Helpers
{
    public class GameQuestion
    {
        public GameQuestion(string text, string summary, params string[] options)
        {
            Text = text;
            Summary = summary;
            Options = options;
        }

        public string Text { get; }

        public string Summary { get; }

        public string[] Options { get; }
    }

    public static class GameQuestions
    {
        public static readonly List<GameQuestion> ThisOrThat = new List<GameQuestion>
        {
            new GameQuestion("Which sounds better?", "Beach or mountains", "Beach", "Mountains"),
            new GameQuestion("Which sounds better?", "Movie night or dinner date", "Movie night", "Dinner date"),
            new GameQuestion("Which one are you?", "Morning person or night owl", "Morning person", "Night owl"),
            new GameQuestion("Which sounds better?", "Cooking together or eating out", "Cooking together", "Eating out"),
            new GameQuestion("Which do you prefer?", "Planned or spontaneous dates", "Planned dates", "Spontaneous dates"),
            new GameQuestion("Which do you prefer?", "Texting or phone calls", "Texting", "Phone calls"),
            new GameQuestion("Which do you prefer?", "Cats or dogs", "Cats", "Dogs"),
            new GameQuestion("Which do you prefer?", "Coffee or tea", "Coffee", "Tea"),
            new GameQuestion("Which sounds better?", "City break or countryside", "City break", "Countryside"),
            new GameQuestion("Which do you prefer?", "Sweet or savoury", "Sweet", "Savoury"),
            new GameQuestion("Which do you prefer?", "Books or films", "Books", "Films"),
            new GameQuestion("Which do you prefer?", "Summer or winter", "Summer", "Winter"),
            new GameQuestion("Which sounds better?", "Staying in or going out", "Staying in", "Going out"),
            new GameQuestion("Which do you prefer?", "Pizza or burger", "Pizza", "Burger"),
            new GameQuestion("Which sounds better?", "Road trip or flight", "Road trip", "Flight"),
            new GameQuestion("Which do you prefer?", "Sunrise or sunset", "Sunrise", "Sunset"),
            new GameQuestion("Which sounds better?", "Concert or theatre", "Concert", "Theatre"),
            new GameQuestion("Which do you prefer?", "Board games or video games", "Board games", "Video games"),
            new GameQuestion("Which do you prefer?", "Rainy day or sunny day", "Rainy day", "Sunny day"),
            new GameQuestion("Which sounds better?", "Breakfast date or late dinner", "Breakfast date", "Late dinner")
        };

        public static readonly List<GameQuestion> Compatibility = new List<GameQuestion>
        {
            new GameQuestion("How do you spend a free Sunday?", "Free Sunday",
                "Outdoors", "Gaming or films", "With friends", "Resting at home"),
            new GameQuestion("What matters most in a relationship?", "Most important",
                "Trust", "Communication", "Having fun", "Loyalty"),
            new GameQuestion("How often do you like to text during the day?", "Texting",
                "All the time", "A few times", "Only to make plans"),
            new GameQuestion("What is your ideal first date?", "First date",
                "Coffee", "Dinner", "A walk", "An activity"),
            new GameQuestion("How do you handle disagreements?", "Disagreements",
                "Talk it out straight away", "Take time to cool off", "Avoid conflict"),
            new GameQuestion("Do you want children one day?", "Children",
                "Yes", "Maybe", "No"),
            new GameQuestion("How tidy are you?", "Tidiness",
                "Very tidy", "Somewhere in between", "Messy"),
            new GameQuestion("Where would you like to live in 5 years?", "In 5 years",
                "Same place", "Another city", "Another country", "Not sure yet"),
            new GameQuestion("How important is fitness to you?", "Fitness",
                "Very important", "Somewhat", "Not really"),
            new GameQuestion("How do you show you care?", "Showing care",
                "Kind words", "Time together", "Gifts", "Helping out"),
            new GameQuestion("Are you more of an introvert or an extrovert?", "Personality",
                "Introvert", "Extrovert", "A bit of both"),
            new GameQuestion("How do you feel about pets?", "Pets",
                "Love them", "They're okay", "Not for me"),
            new GameQuestion("How do you like to celebrate your birthday?", "Birthdays",
                "Big party", "Small group", "Quiet day"),
            new GameQuestion("How do you handle money?", "Money",
                "Saver", "Spender", "Balanced"),
            new GameQuestion("What is your idea of a perfect holiday?", "Holidays",
                "Relaxing on a beach", "Exploring a city", "An adventure", "Staying home"),
            new GameQuestion("How much time together feels right?", "Time together",
                "Most days", "A few times a week", "Weekends"),
            new GameQuestion("How important is faith to you?", "Faith",
                "Very important", "Somewhat", "Not important"),
            new GameQuestion("How do you balance work and life?", "Work and life",
                "Career comes first", "Equal balance", "Life comes first"),
            new GameQuestion("How do you feel about cooking?", "Cooking",
                "Love it", "Only when needed", "Rather not"),
            new GameQuestion("How soon would you say \"I love you\"?", "Saying I love you",
                "Early on", "When it feels right", "It takes a long time")
        };
    }
}
