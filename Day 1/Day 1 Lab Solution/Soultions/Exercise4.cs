namespace Soultions
{
    partial class Program
    {
        static void Exercise4()
        {
            Console.Write("Enter first Number : ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter second Number : ");
            int y = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter third Number : ");
            int z = Convert.ToInt32(Console.ReadLine());

            if(x >= y && x >= z)
            {
                Console.WriteLine($"\n\nLargest = {x}");
            }
            else if(y >= x && y >= z)
            {
                Console.WriteLine($"\n\nLargest = {y}");
            }
            else
            {
                Console.WriteLine($"\n\nLargest = {z}");
            }
        }
    }
}
