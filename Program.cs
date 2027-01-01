using System;

namespace AdditionCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Addition Calculator");
            Console.Write("Enter the first number: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter the second number: ");
            int b = Convert.ToInt32(Console.ReadLine());

            int result = a + b;
            int difference = a - b;
            int product = a * b;
            double division= (double)a/b;

            Console.WriteLine("The total is: " + result);
            Console.WriteLine("The difference is: " + difference);
            Console.WriteLine("The product is: " + product);
            Console.WriteLine("The division is: " + division);

            Console.Read();
        }
    }
}
