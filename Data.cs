using Models;
using System.Collections.Generic;

public class Data
{
    public List<QuoteModel> Quotes { get; } = new()
    {
        new() {
            Text = "Genius is one percent inspiration and ninety-nine percent perspiration.",
            Author = "Thomas Edison"
        },
        new() {
            Text = "You can observe a lot just by watching.",
            Author = "Yogi Berra"
        },
        new() {
            Text = "A house divided against itself cannot stand.",
            Author = "Abraham Lincoln"
        },
        new() {
            Text = "Difficulties increase the nearer we get to the goal.",
            Author = "Johann Wolfgang von Goethe"
        },
        new() {
            Text = "Fate is in your hands and no one elses",
            Author = "Byron Pulsifer"
        },
        new() {
            Text = "Be the chief but never the lord.",
            Author = "Lao Tzu"
        },
        new() {
            Text = "Nothing happens unless first we dream.",
            Author = "Carl Sandburg"
        },
        new() {
            Text = "Well begun is half done.",
            Author = "Aristotle"
        },
        new() {
            Text = "Life is a learning experience, only if you learn.",
            Author = "Yogi Berra"
        },
        new() {
            Text = "Self-complacency is fatal to progress.",
            Author = "Margaret Sangster"
        },
        new() {
            Text = "Peace comes from within. Do not seek it without.",
            Author = "Buddha"
        },
        new() {
            Text = "What you give is what you get.",
            Author = "Byron Pulsifer"
        },
        new() {
            Text = "We can only learn to love by loving.",
            Author = "Iris Murdoch"
        },
        new() {
            Text = "Life is change. Growth is optional. Choose wisely.",
            Author = "Karen Clark"
        },
        new() {
            Text = "You'll see it when you believe it.",
            Author = "Wayne Dyer"
        },
        new() {
            Text = "Today is the tomorrow we worried about yesterday.",
            Author = null
        },
        new() {
            Text = "It's easier to see the mistakes on someone else's paper.",
            Author = null
        },
        new() {
            Text = "Every man dies. Not every man really lives.",
            Author = null
        },
        new() {
            Text = "To lead people walk behind them.",
            Author = "Lao Tzu"
        }
    };
}
