namespace Soultions
{
    partial class Program
    {
        static void Exercise1()
        {

            Console.Write("Enter your name : ");
            string name = Console.ReadLine();
            Console.Write("Enter your age : ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"\n\nHello {name}");
            Console.WriteLine($"Next year you'll be {age + 1} years old");
        }
    }
}
