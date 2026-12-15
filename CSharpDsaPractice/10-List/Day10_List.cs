using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace CSharpDsaPractice._10_List
{
    public class Day10_List
    {
        public static void Run()
        {
            //Easy - Create a List<string> with 3 names, add one more, and print all names using foreach.

            //List<string> names = new List<string>(capacity: 4)
            //{
            //    "ABC", "DEF", "GHI"
            //};
            //names.Add("JKL");
            //foreach (string name in names)
            //{
            //    Console.WriteLine(name);
            //}




            //Medium: Read numbers until the user enters 0.Store them in a List<int>, then print how many numbers there are and their sum.

            //List<int> numbers = new List<int>();
            //int sum = 0;
            //while (true)
            //{
            //    Console.Write("Please enter number (0 to exit): ");
            //    string? input = Console.ReadLine();

            //    // Prevent infinite loop if input stream closes (EOF)
            //    if (input is null) break;

            //    if (int.TryParse(input, out int n))
            //    {
            //        if (n == 0) break;

            //        numbers.Add(n);
            //        sum += n; // Single-pass O(1) accumulation
            //    }
            //    else
            //    {
            //        Console.WriteLine("Invalid Input! Please enter a valid integer.");
            //    }
            //}
            //Console.WriteLine($"Count is: {numbers.Count}");
            //Console.WriteLine($"Sum is: {sum}");




            // Challenge: Remove all even numbers from a List< int >. (Hint: What happens to the indexes when you remove an item ?)

            List<int> numbers = new List<int>(capacity: 20)
            {
                1,2,3,4,5,6,7,8,9,10,11,12,13,14,15,16,17,18,19,20
            };
            Console.WriteLine("Before Checking:");
            //This line converts the entire list into a single formatted string and prints it to the console in one go.
            //string.Join(separator, collection): A static method on the string class that loops through numbers, converts each int to its string representation, and places a single space (" ") between each element
            Console.WriteLine(string.Join(" ", numbers));

            // This line filters the list in-place, deleting every element that matches your condition in a single pass.
            // RemoveAll(Predicate < T > match): A built-in method on List < T > that expects a predicate—a function that takes an item from the list and returns true(remove it) or false(keep it).
            // O(n) time, O(1) space using an internal two-pointer algorithm
            numbers.RemoveAll(n => n % 2 == 0);

            Console.WriteLine("After Checking:");
            Console.WriteLine(string.Join(" ", numbers));
        }
    }
}
