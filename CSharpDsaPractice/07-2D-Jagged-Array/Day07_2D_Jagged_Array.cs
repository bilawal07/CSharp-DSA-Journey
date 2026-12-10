using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDsaPractice._06_2D_Jagged_Array
{
    public class Day07_2D_Jagged_Array
    {
        public static void Run()
        {
            //Easy - Make a 3x3 array with the numbers 1 to 9 and print it as a grid.

            //int[,] arr =
            //{
            //    {1, 2, 3},
            //    {4, 5, 6},
            //    {7, 8, 9 },
            //};
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        Console.Write($"{arr[i,j]}  ");
            //    }
            //    Console.WriteLine();
            //}



            // Medium - Read a 2x3 array from the user and print the sum of each row.

            //int[,] arr = new int[2,3];
            //for (int i = 0; i < 2; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write($"Enter element [{i},{j}]: ");
            //        if (int.TryParse(Console.ReadLine(), out int num))
            //        {
            //            arr[i, j] = num;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid Input! Please enter a valid integer.");
            //            j--;
            //        }
            //    }
            //}
            //Console.WriteLine("\nMatrix and Row Sums:");
            //for (int i = 0; i < arr.GetLength(0); i++)
            //{
            //    int rowSum = 0; // Resets automatically for every new row

            //    for (int j = 0; j < arr.GetLength(1); j++)
            //    {
            //        rowSum += arr[i, j];
            //        Console.Write($"{arr[i, j]}\t");
            //    }

            //    Console.WriteLine($"| Sum: {rowSum}");
            //}



            //Hard - Find the largest number in a 2D array and print it's row and column.

            int[,] arr =
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };
            int largestNumber = arr[0, 0];
            List<(int Row, int Col)> positions = new List<(int, int)>();
            Console.WriteLine("2D Array is below");
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    Console.Write($"{arr[i, j]}  ");
                    if (arr[i, j] > largestNumber)
                    {
                        largestNumber = arr[i, j];
                        positions.Clear(); // Found a new max, discard previous positions
                        positions.Add((i, j));
                    }
                    else if (arr[i, j] == largestNumber)
                    {
                        positions.Add((i, j)); // Tie for max, record this position too
                    }
                }
                Console.WriteLine();
            }
            Console.WriteLine($"\nLargest Number is: {largestNumber}");
            foreach (var pos in positions)
            {
                Console.WriteLine($"Found at Row: {pos.Row}, Column: {pos.Col}");
            }
        }
    }
}
