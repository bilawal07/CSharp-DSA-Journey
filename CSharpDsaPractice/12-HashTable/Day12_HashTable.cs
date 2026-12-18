using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharpDsaPractice._12_HashTable
{
    public class Day12_HashTable
    {
        public static void Run()
        {
            //Easy: Put { 1, 2, 2, 3, 3, 3 } in a HashSet and print how many unique numbers it has.

            //int[] numArr = new int[] { 1, 2, 2, 3, 3, 3 };
            //HashSet<int> numbers = new HashSet<int>(numArr);
            //int uniqueCount = numbers.Count;
            //Console.WriteLine($"Unique numbers are: {uniqueCount}");




            //Medium: Read a word and print whether all its letters are different. (Hint: HashSet<char>)

            //Console.Write("Enter word: ");
            //string word = Console.ReadLine();

            //HashSet<char> seenLetters = new HashSet<char>();
            //bool allDifferent = true;

            //foreach (char letter in word)
            //{
            //    // Add() returns false if 'letter' is already in the HashSet
            //    if (!seenLetters.Add(letter))
            //    {
            //        allDifferent = false;
            //        break;
            //    }
            //}

            //if (allDifferent)
            //{
            //    Console.WriteLine("Letters are different");
            //}
            //else
            //{
            //    Console.WriteLine("Letters are not different");
            //}




            //Challenge: Find the first repeated number in an array, like { 3, 5, 1, 5, 3 } gives 5.

            int[] arr = new int[] { 3, 5, 1, 5, 3 };
            HashSet<int> numbers = new HashSet<int>();
            int? firstRepeated = null;

            foreach (int item in arr)
            {
                if (!numbers.Add(item))
                {
                    firstRepeated = item;
                    break; // Stop immediately once the first repeat is found
                }
            }

            if (firstRepeated.HasValue)
            {
                Console.WriteLine($"First repeated number is: {firstRepeated.Value}");
            }
            else
            {
                Console.WriteLine("No repeated numbers found");
            }

        }
    }
}
