

namespace Soultions
{
    partial class Program
    {
        static void Exercise9()
        {
            int number = -1;
            int sum = 0;

            while(number != 0)
            {
                Console.Write("Enter a number (0 to stop): ");
                number = Convert.ToInt32(Console.ReadLine());
                sum += number;
            }
            Console.WriteLine($"\nThe sum of the entered numbers is: {sum}");
        }
    }
}
