using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double result = 0;

            Console.WriteLine("Hello, welcome to the calculator program!");
            double num1 = CollectUserInput("first");
            double num2 = CollectUserInput("second");

            Console.WriteLine("What type of operation would you like to do?");
            Console.WriteLine("Please enter a for addition, s for subtraction, m for multiplication, or d for division.");

            string answer = Console.ReadLine();

            if (answer == "a")
            {
                result = num1 + num2;
            }
            else if (answer == "s")
            {
                result = num1 - num2;
            }
            else if (answer == "m")
            {
                result = num1 * num2;
            }
            else if (answer == "d")
            {
                result = num1 / num2;
            }

            Console.WriteLine($"The result is {result}");
            Console.WriteLine("Thank you for using the calculator program.");

            Console.ReadKey();
        }
        static double CollectUserInput(string input)
        {
            Console.WriteLine($"Please enter your {input} number:");
            bool success = false;
            while (!success)
            {
                string userNum = Console.ReadLine();
                if (double.TryParse(userNum, out double result))
                {
                    success = true;
                    return result;
                }
                else
                {
                    Console.WriteLine("Input numbers only.");
                }
            }
            Console.WriteLine($"User input collection \"{input}\" failed");
            return 0;
        }
    }
}
