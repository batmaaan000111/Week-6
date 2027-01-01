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
            if(b!=0){
               double division= (double)a/b;
               Console.WriteLine("The division is: " + division);
            }
            else{
               Console.WriteLine("Error");

            }
            

            Console.WriteLine("The total is: " + result);
            Console.WriteLine("The difference is: " + difference);
            Console.WriteLine("The product is: " + product);

            Console.Read();
        }
    }
}
