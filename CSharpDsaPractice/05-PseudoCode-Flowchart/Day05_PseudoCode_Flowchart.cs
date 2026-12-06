using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDsaPractice._05_PseudoCode_Flowchart
{
    public class Day05_PseudoCode_Flowchart
    {
        public static void Run()
        {
            //Easy - Check if a number is positive, negative or zero

            //if (int.TryParse(Console.ReadLine(), out int n))
            //{
            //    if (n > 0)
            //        Console.WriteLine($"{n} is positive number.");
            //    else if (n < 0)
            //        Console.WriteLine($"{n} is negative number.");
            //    else
            //        Console.WriteLine($"{n} is zero.");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid integer.");
            //}



            //Medium - Sum of the numbers from 1 to n

            //Console.Write("Please Enter Number: ");
            //if (int.TryParse(Console.ReadLine(), out int n))
            //{
            //    int sum = 0; // Must initialize to 0 before using +=
            //    for (int i = 1; i <= n; i++)
            //    {
            //        sum += i;
            //    }
            //    Console.WriteLine($"Sum of number from 1 to {n} is: {sum}");
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid integer.");
            //}



            //Hard - Find the second largest number in a list
            int[] list = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int largestNumber = int.MinValue;
            int secondlargest = int.MinValue;
            foreach (int num in list)
            {
                if (num > largestNumber)
                {
                    secondlargest = largestNumber;
                    largestNumber = num;
                }
                else if(num > secondlargest && num != largestNumber)
                {
                    secondlargest = num;
                }
            }
            Console.WriteLine($"Second largest number is: {secondlargest}");
        }
    }
}
