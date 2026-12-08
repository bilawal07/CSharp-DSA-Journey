using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDsaPractice._06_1D_Array
{
    public class Day06_1D_Array
    {
        public static void Run()
        {
            //Easy - Make an array {10, 20, 30, 40, 50} and print it with a for loop, then with foreach loop.

            //int[] arr = { 10, 20, 30, 40, 50 };
            //Console.WriteLine("Print with for loop");
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}

            //Console.WriteLine("\nPrint with foreach loop");
            //foreach (int num in arr)
            //{
            //    Console.WriteLine(num);
            //}



            //Medium - Read 5 numbers from the user into an array, then print their sum and average (Hint: divide by 5.0)

            //int[] arr = new int[5];
            //int sum = 0;
            //Console.WriteLine("Please enter 5 numbers: ");
            //for (int i = 0; i < arr.Length; i++)
            //{
            //    if (int.TryParse(Console.ReadLine(), out int num))
            //    {
            //        arr[i] = num;
            //        sum += num;
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid Input! Please enter a valid number.");
            //        i--; // Stay on the current index to retry
            //    }
            //}
            //double average = sum / 5.0;

            //Console.WriteLine("Array numbers are");
            //foreach (int num in arr)
            //{
            //    Console.WriteLine(num);
            //}

            //Console.WriteLine($"Sum of numbers are: {sum} and their average is: {average}");



            //Hard - Count how many numbers in an array are greater than the average

            int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            int sum = 0;
            int greaterThanAvgCount = 0;
            foreach (int num in arr)
            {
                sum += num;
            }
            double average = sum / arr.Length;
            foreach (int num in arr)
            {
                if (num > average)
                    greaterThanAvgCount++;
            }
            Console.WriteLine($"Count of largest numbers from average: {average} is: {greaterThanAvgCount}");
        }
    }
}
