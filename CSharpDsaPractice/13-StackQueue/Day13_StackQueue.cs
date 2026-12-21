using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Xml.Linq;

namespace CSharpDsaPractice._13_StackQueue
{
    public class Day13_StackQueue
    {
        public static void Run()
        {
            //Easy - Push 1, 2, and 3 onto a Stack, then pop everything. Do the same with a Queue. Print the output of both.

            // 1. Stack (LIFO - Last In, First Out)
            //Stack<int> stack = new Stack<int>();
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);

            //Console.Write("Stack output: ");
            //while (stack.Count > 0)
            //{
            //    Console.Write(stack.Pop() + " ");
            //}

            //Console.WriteLine();

            //// 2. Queue (FIFO - First In, First Out)
            //Queue<int> queue = new Queue<int>();
            //queue.Enqueue(1);
            //queue.Enqueue(2);
            //queue.Enqueue(3);

            //Console.Write("Queue output: ");
            //while (queue.Count > 0)
            //{
            //    Console.Write(queue.Dequeue() + " ");
            //}





            //Medium: Browser Back button. Read commands:
            //visit<page> pushes the page.
            //back pops and shows the previous page.
            //quit stops the program.

            //Stack<string> history = new Stack<string>();

            //while (true)
            //{
            //    Console.Write("> ");
            //    string input = Console.ReadLine()?.Trim();

            //    if (string.IsNullOrEmpty(input))
            //        continue;

            //    if (input.Equals("quit", StringComparison.OrdinalIgnoreCase))
            //    {
            //        break;
            //    }
            //    else if (input.StartsWith("visit ", StringComparison.OrdinalIgnoreCase))
            //    {
            //        string page = input.Substring(6).Trim();
            //        history.Push(page);
            //        Console.WriteLine($"Visited: {page}");
            //    }
            //    else if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
            //    {
            //        if (history.Count > 1)
            //        {
            //            history.Pop(); // Remove current page
            //            Console.WriteLine($"Back to: {history.Peek()}"); // Show previous page
            //        }
            //        else
            //        {
            //            Console.WriteLine("No previous page.");
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Unknown command. Use: visit <page>, back, or quit");
            //    }
            //}





            //Hard - Ticket counter. Read commands:
            //join<name> adds a person to the queue.
            //serve prints and removes the first person.
            //quit stops the program.

            Queue<string> ticketQueue = new Queue<string>();

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                    continue;

                if (input.Equals("quit", StringComparison.OrdinalIgnoreCase))
                {
                    break;
                }
                else if (input.StartsWith("join ", StringComparison.OrdinalIgnoreCase))
                {
                    string name = input.Substring(5).Trim();
                    if (!string.IsNullOrEmpty(name))
                    {
                        ticketQueue.Enqueue(name);
                        Console.WriteLine($"{name} joined the queue.");
                    }
                }
                else if (input.Equals("serve", StringComparison.OrdinalIgnoreCase))
                {
                    if (ticketQueue.Count > 0)
                    {
                        string servedPerson = ticketQueue.Dequeue();
                        Console.WriteLine($"Serving: {servedPerson}");
                    }
                    else
                    {
                        Console.WriteLine("Queue is empty.");
                    }
                }
                else
                {
                    Console.WriteLine("Unknown command. Use: join <name>, serve, or quit");
                }
            }
        }
    }
}
