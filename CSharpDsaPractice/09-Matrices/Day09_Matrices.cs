using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDsaPractice._09_Matrices
{
    public class Day09_Matrices
    {
        public static void Run()
        {
            //Easy: Read a 3x3 matrix and print its main diagonal and the sum of it.

            //int[,] matrix = new int[3, 3];

            //// 1. Read values into the 3x3 matrix
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write($"Enter element [{i},{j}]: ");
            //        if (int.TryParse(Console.ReadLine(), out int n))
            //        {
            //            matrix[i, j] = n;
            //        }
            //        else
            //        {
            //            Console.WriteLine("Invalid Input! Please enter a valid integer.");
            //            j--; // Stay on the same cell until a valid integer is entered
            //        }
            //    }
            //}

            //// 2. Print the 3x3 matrix in grid format
            //Console.WriteLine("\nMatrix:");
            //for (int i = 0; i < 3; i++)
            //{
            //    for (int j = 0; j < 3; j++)
            //    {
            //        Console.Write($"{matrix[i, j]} "); // Console.Write keeps numbers on the same row
            //    }
            //    Console.WriteLine(); // Moves to a new line after each row finishes
            //}

            //// 3. Print main diagonal and calculate its sum
            //int diagonalSum = 0;

            //Console.Write("\nMain Diagonal: ");
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.Write($"{matrix[i, i]} ");
            //    diagonalSum += matrix[i, i];
            //}

            //Console.WriteLine($"\nSum of Main Diagonal: {diagonalSum}");




            //Medium: Add two 2x3 matrices and print the result.

            //int[,] matrixA =
            //{
            //    {1,2,3 },
            //    {4,5,6 }
            //};
            //int[,] matrixB =
            //{
            //    {7,8,9 },
            //    {1,2,3 }
            //};
            //int rows = matrixA.GetLength(0);
            //int cols = matrixA.GetLength(1);
            //int[,] matrixC = new int[rows, cols];
            //for (int i = 0; i < rows; i++)
            //{
            //    for (int j = 0; j < cols; j++)
            //    {
            //        matrixC[i, j] = matrixA[i, j] + matrixB[i, j];
            //    }
            //}

            //PrintMatrix("Matrix A", matrixA);
            //PrintMatrix("Matrix B", matrixB);
            //PrintMatrix("Matrix C (Sum)", matrixC);




            //Challenge: Check if a 3x3 matrix is an identity matrix.

            //An identity matrix is a square matrix where every main diagonal element equals 1 and every non-diagonal element equals 0.
            int[,] matrix =
            {
                { 1, 0, 0 },
                { 0, 1, 0 },
                { 0, 0, 1 }
            };
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool isIdentity = (rows == cols); // False immediately if not a square matrix
            for (int i = 0; i < rows && isIdentity; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    // (i == j && matrix[i, j] != 1) - We are on the diagonal, AND the value is NOT 1 (Rule 1 broken!)
                    // (i != j && matrix[i, j] != 0) - We are off the diagonal, AND the value is NOT 0 (Rule 2 broken!)
                    if ((i == j && matrix[i, j] != 1) || (i != j && matrix[i, j] != 0))
                    {
                        isIdentity = false;
                        break; // Exits inner loop immediately
                    }
                }
            }
            Console.WriteLine(isIdentity ? "Identity Matrix" : "Not an Identity Matrix");
        }

        //Medium: Add two 2x3 matrices and print the result.
        //private static void PrintMatrix(string title, int[,] matrix)
        //{
        //    Console.WriteLine($"\n{title}:");
        //    int rows = matrix.GetLength(0);
        //    int cols = matrix.GetLength(1);

        //    for (int i = 0; i < rows; i++)
        //    {
        //        for (int j = 0; j < cols; j++)
        //        {
        //            Console.Write($"{matrix[i, j]} ");
        //        }
        //        Console.WriteLine();
        //    }
        //}
    }
}
