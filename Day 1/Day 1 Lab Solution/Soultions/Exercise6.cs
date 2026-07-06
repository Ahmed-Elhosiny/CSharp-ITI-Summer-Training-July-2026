namespace Soultions
{
    partial class Program
    {
        /*
         Simple calculator.
Read:
First Number
Operator (+ - * /)
Second Number

        Use switch to perform the operation.

Example

10
*
5

Result = 50

         */

        static void Exercise6()
        {
            Console.Write("Enter first number: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter operator (+, -, *, /): ");
            string op = Console.ReadLine();
            Console.Write("Enter second number: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            double result;

            switch (op)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("\n\nError: Division by zero.");
                        return;
                    }
                    break;
                default:
                    Console.WriteLine("\n\nError: Invalid operator.");
                    return;
            }
            Console.WriteLine($"\n\nResult = {result}");

        }
    }
}
