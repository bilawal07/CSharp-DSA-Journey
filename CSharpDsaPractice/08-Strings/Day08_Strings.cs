using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDsaPractice._08_Strings
{
    public class Day08_Strings
    {
        public static void Run()
        {
            //Easy: Read a word and print it in uppercase, then print its length.

            //StringBuilder wordBuilder = new StringBuilder();
            //Console.Write("Please enter a word: ");

            //while (true)
            //{
            //    // Captures a single keystroke without displaying it on screen so we can validate it first
            //    ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);

            //    // 1. Ignore leading spaces before any character is typed
            //    if (wordBuilder.Length == 0 && keyInfo.Key == ConsoleKey.Spacebar)
            //    {
            //        continue;
            //    }

            //    // 2. Stop immediately if Space or Enter is pressed AFTER typing started
            //    if (wordBuilder.Length > 0 && (keyInfo.Key == ConsoleKey.Spacebar || keyInfo.Key == ConsoleKey.Enter))
            //    {
            //        Console.WriteLine(); // Move cursor to the next line
            //        break;
            //    }

            //    // 3. Handle Backspace so the user can fix typos
            //    if (keyInfo.Key == ConsoleKey.Backspace && wordBuilder.Length > 0)
            //    {
            //        // Removes the last character from memory and visually erases it from the console screen
            //        wordBuilder.Length--;
            //        Console.Write("\b \b");
            //        continue;
            //    }

            //    // 4. Accept valid printable characters
            //    if (!char.IsControl(keyInfo.KeyChar))
            //    {
            //        wordBuilder.Append(keyInfo.KeyChar);
            //        Console.Write(keyInfo.KeyChar); // Echo character on screen
            //    }
            //}
            //string word = wordBuilder.ToString();
            //Console.WriteLine(word.ToUpper());
            //Console.WriteLine(word.Length);




            // Medium: Count the vowels (a, e, i, o, u) in a word. (Hint: loop over the characters.)

            //string word = "Simultaneously";
            //char[] vowels = { 'a', 'e', 'i', 'o', 'u' };
            //int vowelCount = 0;
            //for (int i = 0; i < word.Length; i++)
            //{
            //    if (vowels.Contains(char.ToLower(word[i]))) vowelCount++;
            //}
            //Console.WriteLine(vowelCount);




            //Challenge: Reverse a string with a loop and a StringBuilder, without any built-in reverse. (Hint: start from the last index.)
            string word = "Pakistan";
            StringBuilder reversedWord = new StringBuilder(word.Length);
            for (int i=word.Length - 1; i >= 0; i--)
            {
                reversedWord.Append(word[i]);
            }
            Console.WriteLine($"Actual word is: {word} and it's reverse is: {reversedWord}");
        }
    }
}