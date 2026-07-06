namespace Soultions
{
    partial class Program
    {
        static void Exercise3()
        {

            Console.Write("Enter your grade : ");
            int grade = Convert.ToInt32(Console.ReadLine());

            if (grade >= 90 && grade <= 100)
            {
                Console.WriteLine("Your grade is A");
            }
            else if (grade >= 80 && grade <= 89)
            {
                Console.WriteLine("Your grade is B");
            }
            else if (grade >= 70 && grade <= 79)
            {
                Console.WriteLine("Your grade is C");
            }
            else if (grade >= 60 && grade <= 69)
            {
                Console.WriteLine("Your grade is D");
            }
            else if (grade < 60)
            {
                Console.WriteLine("Your grade is F");
            }
            else
            {
                Console.WriteLine("Invalid grade");
            }
        }
    }
}
