namespace Soultions
{
    partial class Program
    {
        static void Exercise2()
        {
            Console.Write("Enter first Number : ");
            double x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second Number : ");
            double y = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"\n\nSum = {x + y}");
            Console.WriteLine($"Difference =  {x - y}");
            Console.WriteLine($"Product = {x * y}");
            Console.WriteLine($"Division = {x / y}");
        }
    }
}
