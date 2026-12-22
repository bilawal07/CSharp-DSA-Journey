using CSharpDsaPractice._04_Classes_Objects;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace CSharpDsaPractice._14_LinkedList
{
    public class Day14_LinkedList
    {
        public static void Run()
        {
            //Easy: Create a LinkedList<string> with "A", "B", and "C". Add "Z" at the front and print all items.

            //LinkedList<string> letters = new LinkedList<string>(new[] {"A", "B", "C"});
            //letters.AddFirst("Z");
            //foreach (string item in letters)
            //{
            //    Console.WriteLine(item);
            //}




            //Medium: Print a LinkedList<int> backwards, starting at Last and using Previous.

            //LinkedList<int> numbers = new LinkedList<int>(new[] {1,2,3,4,5,6,7,8,9});
            //LinkedListNode<int> current = numbers.Last;
            //while (current != null)
            //{
            //    Console.WriteLine(current.Value);
            //    current = current.Previous;
            //}




            //Challenge: Remove all even numbers from a LinkedList<int> while walking through it.
            //💡 Hint: What happens to current.Next after you remove current? Save the next node before removing the current one.

            LinkedList<int> numbers = new LinkedList<int>(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 });

            LinkedListNode<int>? current = numbers.First;

            while (current != null)
            {
                // 1. Save the next node BEFORE removing current (otherwise current.Next becomes null!)
                LinkedListNode<int>? nextNode = current.Next;

                if (current.Value % 2 == 0)
                {
                    // 2. Pass the NODE (O(1)), not current.Value (O(n))
                    numbers.Remove(current);
                }

                // 3. Move to the saved next node
                current = nextNode;
            }

            // Print remaining odd numbers
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }

        }
    }
}
