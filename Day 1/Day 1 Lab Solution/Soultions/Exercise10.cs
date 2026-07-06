
namespace Soultions
{
    partial class Program
    {
        static void Exercise10()
        {
            string passoword;

            do
            {
                Console.Write("Enter password: ");
                passoword = Console.ReadLine();
                if (passoword != "ITI123")
                {
                    Console.WriteLine("Incorrect password. Please try again.");
                }


            } while (passoword != "ITI123");

            Console.WriteLine("\nWelcome to ITI!");
        }
    }
}
