namespace Soultions
{
    partial class Program
    {
        static void Bonus()
        {
            Random random = new Random();

            do
            {
                int randomNumber = random.Next(1, 101);
                //Console.WriteLine(randomNumber);
                int attempts = 0;
                do
                {
                    attempts++;
                    Console.Write("Guess the number between 1 and 100: ");

                    int userGuess = Convert.ToInt32(Console.ReadLine());

                    if (userGuess < 1 || userGuess > 100)
                    {
                        Console.WriteLine("Please enter a number between 1 and 100.");
                        continue;
                    }

                    if (userGuess < randomNumber)
                    {
                        Console.WriteLine("Too Low");
                    }
                    else if (userGuess > randomNumber)
                    {
                        Console.WriteLine("Too High");
                    }
                    else
                    {
                        Console.WriteLine($"Correct! You guessed it in {attempts} attempts.");
                        break;
                    }
                } while (true);

                Console.Write("Do you want to play again? (yes/no): ");
                string playAgain = Console.ReadLine();

                if (playAgain != "yes")
                {
                    Console.WriteLine("Thank you for playing!");
                    break;
                }
            } while(true);



        }
    }
}
