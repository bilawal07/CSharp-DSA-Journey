using System;
using System.Collections.Generic;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace CSharpDsaPractice._15_SortedSet_SortedDictionary
{
    public class Day15_SortedSet_SortedDictionary
    {
        public static void Run()
        {
            //Easy: Add { 50, 20, 40, 20, 10 } to a SortedSet and print the items. What do you notice?

            //SortedSet<int> set = new SortedSet<int>();
            //set.Add(50);
            //set.Add(20);
            //set.Add(40);
            //set.Add(20);
            //set.Add(10);
            //foreach (int num in set)
            //{
            //    Console.WriteLine(num);
            //}




            //Medium: Store the marks of 3 students in a SortedDictionary and print them in alphabetical order of their names.

            //SortedDictionary<string, int> marks = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            //{
            //    { "Qaiser",70 },
            //    { "Sibghat",70 },
            //    { "Asjad",70 }
            //};
            //foreach (KeyValuePair<string, int> mark in marks)
            //{
            //    Console.WriteLine($"{mark.Key} - {mark.Value}");
            //}




            //Challenge: Put { 45, 60, 72, 80, 91 } in a SortedSet and print how many scores are between 60 and 80, including both boundaries. Hint: Use GetViewBetween().

            //SortedSet<int> list = new SortedSet<int>() { 45, 60, 72, 80, 91 };
            //foreach (int num in list.GetViewBetween(60, 80))
            //{
            //    Console.WriteLine(num);
            //}

            SortedSet<int> scores = new SortedSet<int> { 45, 60, 72, 80, 91 };
            SortedSet<int> range = scores.GetViewBetween(60, 80);
            Console.WriteLine($"Count: {range.Count}"); // Output: 3

        }
    }
}
