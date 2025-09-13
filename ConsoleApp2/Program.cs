

using System;

namespace ConsoleApp2
{
    class Program
    { 
        static void Main()
        {
            Console.WriteLine("Enter the number");
            int num1 = Convert.ToInt32(Console.ReadLine());

            if (num1 %2 ==0)
            {
                Console.WriteLine("The number is even");
            }
            else
            {
                Console.WriteLine("The number is odd");
            }

            Console.WriteLine("Enter the number");
            int num2 = Convert.ToInt32(Console.ReadLine());

            if(num2 <0)
            {
                Console.WriteLine("The number is negative");
            }
            else if(num2 > 0)
            {
                Console.WriteLine("The number is positive");
            }
            else
            {
                Console.WriteLine("The number is zero");
            }


            Console.WriteLine("Enter the Year");
            int num3 = Convert.ToInt32(Console.ReadLine());

            if((num3 % 4 == 0 && num3 % 100 != 0) || (num3 % 400 == 0))
            {
                Console.WriteLine("The year is a leap year");
            }
            else
            {
                Console.WriteLine("The year is not a leap year");
            }


            Console.WriteLine("Enter the Mark");
            int num4 = Convert.ToInt32(Console.ReadLine());

            if(num4 >= 90)
            {
                Console.WriteLine("The grade is A");
            }
            else if(num4 >= 80)
            {
                Console.WriteLine("The grade is B");
            }
            else if(num4 >= 70)
            {
                Console.WriteLine("The grade is C");
            }
            else if(num4 >= 60)
            {
                Console.WriteLine("The grade is D");
            }
            else if(num4 >= 50)
            {
                Console.WriteLine("The grade is E");
            }
            else
            {
                Console.WriteLine("The grade is F");
            }

        }
    }
}