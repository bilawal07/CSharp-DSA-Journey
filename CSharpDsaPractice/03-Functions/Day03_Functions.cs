using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace CSharpDsaPractice._03_Functions
{
    public class Day03_Functions
    {
        //Easy - Write IsEven(int n) that returns true or false, and use it in a loop to print the even numbers from 1 to 10.
        //public static void Run()
        //{
        //    for (int i = 1; i <= 10; i++)
        //    {
        //        if(Day03_Functions.IsEven(i))
        //        Console.WriteLine($"{i} is even number.");
        //    }
        //}
        //public static bool IsEven(int n) => n % 2 == 0;


        //Medium - Write Swap(ref int a, ref int b) and test it with 3 and 8.
        //public static void Run()
        //{
        //    int n1 = 3;
        //    int n2 = 8;
        //    Console.WriteLine($"Values before swap n1: {n1}, n2: {n2}");
        //    Swap(ref n1, ref n2);
        //    Console.WriteLine($"Values after swap n1: {n1}, n2: {n2}");
        //}
        //public static void Swap(ref int a, ref int b)
        //{
        //    int temp;
        //    temp = a;
        //    a = b;
        //    b = temp;
        //}


        //Hard - Write MinMax(int[] arr, out int min, out int max) that finds both in one loop. Test it with {4, 9, 1, 7}.
        public static void Run()
        {
            int[] numbers = { 4, 9, 1, 7 };
            MinMax(numbers, out int minNum, out int maxNum);
            Console.WriteLine($"Min number is: {minNum} and Max number is: {maxNum}");
        }
        public static void MinMax(int[] arr, out int min, out int max)
        {
            min = arr[0];
            max = arr[0];
            foreach (int num in arr)
            {
                if(num < min) { min = num; }
                if(num > max) { max = num; }
            }
        }
    }
}
