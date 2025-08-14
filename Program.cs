using System;
using System.Collections.Generic;
using System.Linq;

namespace HangmanCSharp
{
    class Program
    {
        static readonly string[] DefaultWords = new[]
        {
            "developer","algorithm","interface","database","network",
            "controller","microservice","container","security","pipeline",
            "yoga","kravmaga","pose","gesture","training",
            "springboot","comfyui","render","gateway","monitor"
        };

        static readonly string[] States = new[]
        {
            // 0 wrong
            """
             +---+
             |   |
                 |
                 |
                 |
                 |
            =========
            """,
            // 1 wrong
            """
             +---+
             |   |
             O   |
                 |
                 |
                 |
            =========
            """,
            // 2 wrong
            """
             +---+
             |   |
             O   |
             |   |
                 |
                 |
            =========
            """,
            // 3 wrong
            """
             +---+
             |   |
             O   |
            /|   |
                 |
                 |
            =========
            """,
            // 4 wrong
            """
             +---+
             |   |
             O   |
            /|\  |
                 |
                 |
            =========
            """,
            // 5 wrong
            """
             +---+
             |   |
             O   |
            /|\  |
            /    |
                 |
            =========
            """,
            // 6 wrong (game over)
            """
             +---+
             |   |
             O   |
            /|\  |
            / \  |
                 |
            =========
            """
        };

        static void Main(string[] args)
        {
            Console.Title = "Hangman (C# .NET)";
            ShowIntro();

            while (true)
            {
                string secret = PickWord(args);
                PlayGame(secret);

                Console.Write("\nPlay again? (y/n): ");
                var again = Console.ReadKey(true).KeyChar;
                if (char.ToLowerInvariant(again) != 'y') break;
                Console.Clear();
            }
        }

        static void ShowIntro()
        {
            Console.WriteLine("======================================");
            Console.WriteLine("          H A N G M A N  (C#)         ");
            Console.WriteLine("======================================");
            Console.WriteLine("Guess the word by entering letters. You have 6 wrong attempts.");
            Console.WriteLine("Type '?' to get a hint (costs 1 wrong attempt).");
            Console.WriteLine("Type '!' to guess the whole word.");
            Console.WriteLine("--------------------------------------\n");
        }

        static string PickWord(string[] args)
        {
            // If user passed a custom word via args[0], use it; otherwise random from default list
            string? wordFromArgs = args != null && args.Length > 0 ? args[0] : null;
            string chosen;
            if (!string.IsNullOrWhiteSpace(wordFromArgs))
            {
                chosen = new string(wordFromArgs.Trim().ToLowerInvariant().Where(char.IsLetter).ToArray());
            }
            else
            {
                var rnd = new Random();
                chosen = DefaultWords[rnd.Next(DefaultWords.Length)];
            }
            return chosen;
        }

        static void PlayGame(string secret)
        {
            var secretChars = secret.ToCharArray();
            var revealed = new char[secret.Length];
            for (int i = 0; i < revealed.Length; i++) revealed[i] = '_';

            var wrongGuesses = new HashSet<char>();
            var correctGuesses = new HashSet<char>();
            int wrongCount = 0;
            const int maxWrong = 6;

            while (true)
            {
                Console.WriteLine(States[wrongCount]);
                Console.Write("Word: ");
                PrintRevealed(revealed);
                Console.Write($"    Wrong: [{string.Join(' ', wrongGuesses)}]  Attempts left: {maxWrong - wrongCount}\n");

                if (!revealed.Contains('_'))
                {
                    Console.WriteLine("\n🎉 You win! The word was: " + secret);
                    break;
                }

                if (wrongCount >= maxWrong)
                {
                    Console.WriteLine("\n💀 Game over! The word was: " + secret);
                    break;
                }

                Console.Write("\nEnter a letter (a-z), '?' for hint, '!' to guess word: ");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input)) { Console.WriteLine("Please type something."); continue; }

                input = input.Trim().ToLowerInvariant();

                if (input == "?")
                {
                    // reveal one random hidden letter (cost: 1 wrong attempt)
                    var hiddenIndices = Enumerable.Range(0, secret.Length).Where(i => revealed[i] == '_').ToList();
                    if (hiddenIndices.Count > 0)
                    {
                        var rnd = new Random();
                        int idx = hiddenIndices[rnd.Next(hiddenIndices.Count)];
                        char letter = secretChars[idx];
                        RevealLetter(letter, secretChars, revealed);
                        correctGuesses.Add(letter);
                        wrongCount++; // cost
                        Console.WriteLine($"Hint used: revealed '{letter}'. (-1 attempt)");
                    }
                    else
                    {
                        Console.WriteLine("No letters left to reveal!");
                    }
                    continue;
                }

                if (input == "!")
                {
                    Console.Write("Enter your full word guess: ");
                    var guess = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
                    if (guess == secret)
                    {
                        for (int i = 0; i < secret.Length; i++) revealed[i] = secret[i];
                        Console.WriteLine("Correct! 🎯");
                    }
                    else
                    {
                        wrongCount++;
                        Console.WriteLine("Incorrect full-word guess.");
                    }
                    continue;
                }

                if (input.Length != 1 || !char.IsLetter(input[0]))
                {
                    Console.WriteLine("Please enter a single letter (a-z).");
                    continue;
                }

                char c = input[0];
                if (correctGuesses.Contains(c) || wrongGuesses.Contains(c))
                {
                    Console.WriteLine("You already tried that letter.");
                    continue;
                }

                if (secret.Contains(c))
                {
                    correctGuesses.Add(c);
                    RevealLetter(c, secretChars, revealed);
                    Console.WriteLine($"Nice! '{c}' is in the word.");
                }
                else
                {
                    wrongGuesses.Add(c);
                    wrongCount++;
                    Console.WriteLine($"Nope! '{c}' is not in the word.");
                }
            }
        }

        static void RevealLetter(char c, char[] secret, char[] revealed)
        {
            for (int i = 0; i < secret.Length; i++)
            {
                if (secret[i] == c) revealed[i] = c;
            }
        }

        static void PrintRevealed(char[] revealed)
        {
            for (int i = 0; i < revealed.Length; i++)
            {
                Console.Write(revealed[i]);
                if (i < revealed.Length - 1) Console.Write(' ');
            }
            Console.WriteLine();
        }
    }
}