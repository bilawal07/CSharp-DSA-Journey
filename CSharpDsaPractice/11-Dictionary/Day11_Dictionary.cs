using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Intrinsics.X86;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CSharpDsaPractice._11_Dictionary
{
    public class Day11_Dictionary
    {
        public static void Run()
        {
            //Easy: Create a Dictionary of 3 students and their marks, then print every pair using foreach.

            //Dictionary<string, int> students = new Dictionary<string, int>()
            //{
            //    {"ABC", 60},
            //    {"DEF", 70 },
            //    {"GHI", 80 }
            //};
            //foreach (KeyValuePair<string, int> student in students)
            //{
            //    Console.WriteLine($"Student: {student.Key}, Marks: {student.Value}");
            //}




            //Medium: Create a phone book with 3 names. Ask the user for a name and print the phone number or "Not found" using TryGetValue().

            //Dictionary<string, string> phoneBook = new Dictionary<string, string>()
            //{
            //    {"ABC", "03158765432" },
            //    {"DEF", "03456835783" },
            //    {"GHI", "03345833510" }
            //};
            //Console.Write("Enter name: ");
            //string name = Console.ReadLine();
            //// TryGetValue searches phoneBook for a matching 'name' key. If found, it assigns the matching phone number to 'phoneNumber' via 'out' and returns true.
            //if (phoneBook.TryGetValue(name, out string phoneNumber)){
            //    Console.WriteLine(phoneNumber);
            //}
            //else {
            //    Console.WriteLine("Not Found");
            //}




            //Challenge: Read a sentence and count how many times each word appears. Hint: Use Split(' ')

            Console.Write("Enter a sentence: ");
            string sentence = Console.ReadLine();

            // Split words and ignore accidental extra spaces
            string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, int> counts = new Dictionary<string, int>();

            // Count each word using TryGetValue (defaults to 0 if word is not found)
            foreach (string word in words)
            {
                counts.TryGetValue(word, out int currentCount);
                counts[word] = currentCount + 1;
            }

            // Display the results
            Console.WriteLine("\nWord Frequencies:");

            foreach (KeyValuePair<string, int> count in counts)
            {
                Console.WriteLine($"Word '{count.Key}' appears {count.Value} times");
            }
        }
    }
}
