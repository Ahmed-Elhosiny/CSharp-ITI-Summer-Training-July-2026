
namespace Soultions
{
    partial class Program
    {
        static void Exercise7()
        {
            for(int i = 2; i <= 100; i++)
            {
               if(i % 2 == 0)
               {
                    Console.WriteLine(i);
                }
            }

            // Alternative solution
            for(int i = 2; i <= 100; i += 2)
            {
                Console.WriteLine(i);
            }
        }
    }
}
