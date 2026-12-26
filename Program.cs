using System.Security.Cryptography;
using System.Threading.Channels;

namespace random_game
{
    internal class Program
    {
        private static string? attempts;

        static void Main(string[] args)
        {
            Random random = new Random();
            string playAgain;
            do
            {
                int number = random.Next(1, 100);
                int guess = 0;
                int attempts = 0;
                while (guess != number)
                {
                    Console.WriteLine("Enter your guess:");
                    guess = Convert.ToInt32(Console.ReadLine());
                    attempts++;
                    if (guess > number)
                    {
                        Console.WriteLine("Too high!");
                    }
                    else if (guess < number)
                    {
                        Console.WriteLine("Too low!");
                    }
                    else
                    {
                        Console.WriteLine("Correct!");

                    }


                }
                Console.WriteLine("Game Over!");
                Console.WriteLine("Your attempts: " + attempts);
                if (attempts <= 3 && attempts >= 0)
                {
                    Console.WriteLine("Excellent");
                }
                else if (attempts >= 4 && attempts <= 6)
                {
                    Console.WriteLine("good job");
                }
                else if (attempts >= 7 && attempts <= 10)
                {
                    Console.WriteLine("not bad");
                }
                else Console.WriteLine("keep practice");

                Console.WriteLine("\nDo you want to play again? (yes/no)");
                playAgain = Console.ReadLine().ToLower();

            } while (playAgain == "yes");

            Console.WriteLine("Thanks for playing!");





        }
    }
}

