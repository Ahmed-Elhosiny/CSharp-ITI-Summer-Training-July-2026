namespace Soultions
{
    partial class Program
    {
        static void Bonus()
        {

            do
            {
                int randomNumber = new Random().Next(1, 101);
                int attempts = 0;
                do
                {
                    attempts++;
                    Console.Write("Guess the number between 1 and 100: ");
                    int userGuess = Convert.ToInt32(Console.ReadLine());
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
                        Console.WriteLine("Correct!");
                        Console.WriteLine($"You guessed the number in {attempts} attempts.\n");
                        break;
                    }
                } while (true);

                string playAgain;
                Console.Write("Do you want to play again? (yes/no): ");
                playAgain = Console.ReadLine();

                if (playAgain.ToLower() != "yes")
                {
                    Console.WriteLine("Thank you for playing!");
                    break;
                }
            } while(true);



        }
    }
}
