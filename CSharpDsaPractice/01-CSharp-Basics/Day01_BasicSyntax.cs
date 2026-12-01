using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDsaPractice._01_CSharp_Basics
{
    public class Day01_BasicSyntax
    {
        public static void Run()
        {
            //Easy Task - Ask for a name and age, then print "Hi Sara, next year you will be 26".
            //Console.Write("Please enter your name: ");
            //string name = Console.ReadLine();
            //Console.Write("Now enter your current age: ");
            //int age = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"Hi {name}, next year you will be {age+1}.");


            //Medium Task - Read two numbers and print their sum, difference, product, quotient and remainder.
            //Console.Write("Enter 1st No. : ");
            //long n1 = long.Parse(Console.ReadLine());
            //Console.Write("Enter 2nd No. : ");
            //long n2 = long.Parse(Console.ReadLine());
            //Console.WriteLine($"Sum of {n1} and {n2} is : {n1+n2}", n1, n2);
            //Console.WriteLine($"Subtraction of {n1} from {n2} is : {n2-n1}", n1, n2);
            //Console.WriteLine($"Multiplication of {n1} and {n2} is : {n1*n2}", n1, n2);
            //Console.WriteLine($"Division of {n2} by {n1} is : {(n1 != 0 ? ((double)n2 / n1).ToString() : "Cannot divide by zero")}");
            //Console.WriteLine($"Integer Division of {n2} by {n1} is : {(n1 != 0 ? (n2 / n1).ToString() : "Cannot divide by zero")}");
            //Console.WriteLine($"Remainder of {n2} divided by {n1} is : {(n1 != 0 ? (n2 % n1).ToString() : "Cannot divide by zero")}");


            //Hard Task - Read a number of seconds and print it as hours, minutes and seconds.
            Console.Write("Enter Seconds : ");
            long inputSeconds = long.Parse(Console.ReadLine());
            long hours = inputSeconds / 3600;
            long minutes = (inputSeconds % 3600) / 60;
            long seconds = inputSeconds % 60;
            Console.WriteLine($"{hours}h {minutes}m {seconds}s");
        }
    }
}