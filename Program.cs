namespace Assignment3;
class Program
{
    static void Main()
    {
        var random = new Random();

        int secret = random.Next(1, 10); // 1..100
        var guesses = new List<int>();

        Console.WriteLine("Welcome to Guess the Number! I'm thinking of a number between 1 and 100...");

        while (true)
        {
            Console.Write("Your guess: ");
            var line = Console.ReadLine();
            if (line == null) continue;

            if (line.Trim().Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            if (int.TryParse(line, out int guess) && guess >= 1 && guess <= 100)
            {
                guesses.Add(guess);

                if (guess < secret)
                    Console.WriteLine("Higher!");
                else if (guess > secret)
                    Console.WriteLine("Lower!");
                else
                {
                    Console.WriteLine("Correct!");
                    Console.Write($"You found it in {guesses.Count} guesses: {string.Join(", ", guesses)}");
                    break;
                }
            }
            else
            {
                Console.WriteLine("Ungültige Eingabe, bitte eine Zahl zwischen 1 und 100 eingeben.");
            }
        }

        Console.WriteLine("Deine Vermutungen: " + string.Join(", ", guesses));
    }
}