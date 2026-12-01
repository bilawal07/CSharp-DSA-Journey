using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharpDsaPractice._02_Conditional_Control_Statements
{
    public class Day02_Conditional_Control_Statements
    {
        public static void Run()
        {
            // Easy Task - Print 1 to 10 and say whether each number is even or odd.
            //for(int i = 0; i <= 10; i++)
            //{
            //    if(i % 2 == 0)
            //    {
            //        Console.WriteLine($"Even Number: {i}");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"Odd Number: {i}");
            //    }
            //}


            // Medium Task - Read a number and print the sum of its digits using a while loop (1234 gives 10).
            //Console.Write("Enter a Number: ");
            //long nmbr = long.Parse(Console.ReadLine());
            //long sum = 0;
            //while (nmbr > 0)
            //{
            //    sum += nmbr % 10; // Get the last digit and add it to sum
            //    nmbr /= 10;       // Remove the last digit
            //}
            //Console.WriteLine($"Sum of digits: {sum}");


            // Hard Task - The program secretly picks 7. Keep asking for a guess until it is right, print "Too high" or "Too low" each time, and print the number of tries at the end.
            int secret = 7, tries = 0, guessNmbr = 0;
            do
            {
                Console.Write("Guess Number: ");
                if(!int.TryParse(Console.ReadLine(), out guessNmbr))
                {
                    Console.WriteLine("Please enter a valid number.");
                    continue; // Skips the rest of the loop without counting a try
                }
                tries++;
                if(guessNmbr > secret)
                {
                    Console.WriteLine("Too High");
                }
                else if(guessNmbr < secret)
                {
                    Console.WriteLine("Too Low");
                }
            }
            while (guessNmbr != secret);
            Console.WriteLine($"Got it in {tries} {(tries == 1 ? "try" : "tries")}!");
        }
    }
}
