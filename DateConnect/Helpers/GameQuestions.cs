using System.Collections.Generic;

namespace DateConnect.Helpers
{
    // Stores one game question with its short summary and answer options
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

    // Contains the predefined questions for all four games
    public static class GameQuestions
    {
        // Two-choice questions for This or That game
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

        // Compatibility game: Questions about personality, lifestyle and relationship preferences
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

        // Would You Rather game: Questions where players choose between two different situations
        public static readonly List<GameQuestion> WouldYouRather = new List<GameQuestion>
        {
            new GameQuestion("Would you rather...", "Travel the world or own your dream home", "Travel the world", "Own your dream home"),
            new GameQuestion("Would you rather...", "Be able to fly or be invisible", "Be able to fly", "Be invisible"),
            new GameQuestion("Would you rather...", "Never use social media or never watch TV", "Never use social media", "Never watch TV"),
            new GameQuestion("Would you rather...", "Live by the sea or live in the mountains", "Live by the sea", "Live in the mountains"),
            new GameQuestion("Would you rather...", "Have a pet dragon or have a pet unicorn", "Have a pet dragon", "Have a pet unicorn"),
            new GameQuestion("Would you rather...", "Always be early or always be late", "Always be early", "Always be late"),
            new GameQuestion("Would you rather...", "Give up chocolate or give up cheese", "Give up chocolate", "Give up cheese"),
            new GameQuestion("Would you rather...", "Read minds or see the future", "Read minds", "See the future"),
            new GameQuestion("Would you rather...", "Only eat pizza or only eat pasta", "Only eat pizza", "Only eat pasta"),
            new GameQuestion("Would you rather...", "Have a big wedding or have a small wedding", "Have a big wedding", "Have a small wedding"),
            new GameQuestion("Would you rather...", "Win the lottery or find true love", "Win the lottery", "Find true love"),
            new GameQuestion("Would you rather...", "Go camping or stay in a hotel", "Go camping", "Stay in a hotel"),
            new GameQuestion("Would you rather...", "Talk to animals or speak every language", "Talk to animals", "Speak every language"),
            new GameQuestion("Would you rather...", "Be famous or be rich", "Be famous", "Be rich"),
            new GameQuestion("Would you rather...", "Live without music or live without films", "Live without music", "Live without films"),
            new GameQuestion("Would you rather...", "Explore space or explore the ocean", "Explore space", "Explore the ocean"),
            new GameQuestion("Would you rather...", "Have breakfast in bed or have dinner on a rooftop", "Have breakfast in bed", "Have dinner on a rooftop"),
            new GameQuestion("Would you rather...", "Sing in public or dance in public", "Sing in public", "Dance in public"),
            new GameQuestion("Would you rather...", "Relive one day or skip ahead 10 years", "Relive one day", "Skip ahead 10 years"),
            new GameQuestion("Would you rather...", "Never be cold or never be hot", "Never be cold", "Never be hot")
        };

        // Never Have I Ever game: Questions about the players' past experiences
        public static readonly List<GameQuestion> NeverHaveIEver = new List<GameQuestion>
        {
            new GameQuestion("Never have I ever been on a blind date", "Been on a blind date", "I have", "I haven't"),
            new GameQuestion("Never have I ever fallen asleep on a date", "Fallen asleep on a date", "I have", "I haven't"),
            new GameQuestion("Never have I ever sung karaoke", "Sung karaoke", "I have", "I haven't"),
            new GameQuestion("Never have I ever travelled alone", "Travelled alone", "I have", "I haven't"),
            new GameQuestion("Never have I ever cried at a film", "Cried at a film", "I have", "I haven't"),
            new GameQuestion("Never have I ever sent a text to the wrong person", "Sent a text to the wrong person", "I have", "I haven't"),
            new GameQuestion("Never have I ever forgotten someone's name", "Forgotten someone's name", "I have", "I haven't"),
            new GameQuestion("Never have I ever gone skydiving", "Gone skydiving", "I have", "I haven't"),
            new GameQuestion("Never have I ever cooked a meal for a date", "Cooked a meal for a date", "I have", "I haven't"),
            new GameQuestion("Never have I ever stayed up all night talking", "Stayed up all night talking", "I have", "I haven't"),
            new GameQuestion("Never have I ever been in a long-distance relationship", "Been in a long-distance relationship", "I have", "I haven't"),
            new GameQuestion("Never have I ever danced in the rain", "Danced in the rain", "I have", "I haven't"),
            new GameQuestion("Never have I ever lied about my age", "Lied about my age", "I have", "I haven't"),
            new GameQuestion("Never have I ever had a crush on a teacher", "Had a crush on a teacher", "I have", "I haven't"),
            new GameQuestion("Never have I ever gone on a road trip with friends", "Gone on a road trip with friends", "I have", "I haven't"),
            new GameQuestion("Never have I ever eaten something I couldn't pronounce", "Eaten something I couldn't pronounce", "I have", "I haven't"),
            new GameQuestion("Never have I ever been to a music festival", "Been to a music festival", "I have", "I haven't"),
            new GameQuestion("Never have I ever written a love letter", "Written a love letter", "I have", "I haven't"),
            new GameQuestion("Never have I ever laughed so hard I cried", "Laughed so hard I cried", "I have", "I haven't"),
            new GameQuestion("Never have I ever looked up a date online before meeting", "Looked up a date online before meeting", "I have", "I haven't")
        };
    }
}