using System;

namespace Calculator
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("My Calculator App");

            // first number
            Console.WriteLine("Enter your first number");

            double number1 = Convert.ToDouble(Console.ReadLine());




            //second numnber
            Console.WriteLine("Enter your Second number");

            double number2 = Convert.ToDouble(Console.ReadLine());


            // your sign 
            Console.WriteLine("Enter your sign (+ , - , /, +) ");
            char op = Convert.ToChar(Console.ReadLine());


            double result = 0;


            if (op == '+')
            {
                result = number1 + number2;
                Console.WriteLine(result);
            }
            else if (op == '-')
            {

                result = number1 - number2;
                Console.WriteLine(result);
            }
            else if (op == '*')
            {

                result = number1 * number2;
                Console.WriteLine(result);
            }

            else if (op == '%')
            {

                result = number1 % number2;
                Console.WriteLine(result);
            }



        }
    }
}