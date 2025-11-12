using System;
using System.Linq;

namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Task 5 — Loops and Arrays\n");

            SumFromOneToN();
            Console.WriteLine();
            PrintWhileExample();
            Console.WriteLine();
            SumArrayElements();
        }

        // Sum numbers from 1..n using a for loop (uses formula for O(1) result when possible)
        static void SumFromOneToN()
        {
            int n = ReadInt("Enter a positive integer n: ");
            if (n < 1)
            {
                Console.WriteLine("n must be at least 1.");
                return;
            }

            // Formula n*(n+1)/2 to avoid looping when not needed
            long sum = (long)n * (n + 1) / 2;
            Console.WriteLine($"Sum from 1 to {n} is: {sum}");
        }

        // Demonstrates while with continue/break
        static void PrintWhileExample()
        {
            int start = ReadInt("Enter starting integer (will print until 20): ");
            int i = start;
            while (i <= 20)
            {
                if (i == 15) break; // stop at 15
                if (i % 4 == 0) { i++; continue; } // skip multiples of 4
                Console.WriteLine(i);
                i++;
            }
        }

        // Read an array and compute its sum using LINQ
        static void SumArrayElements()
        {
            int size = ReadInt("Enter array size: ");
            if (size <= 0)
            {
                Console.WriteLine("Size must be positive.");
                return;
            }

            int[] arr = new int[size];
            for (int idx = 0; idx < size; idx++) arr[idx] = ReadInt($"Enter element #{idx + 1}: ");

            int total = arr.Sum();
            Console.WriteLine($"Sum of array elements: {total}");
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int v)) return v;
                Console.WriteLine("Invalid integer — try again.");
            }
        }
    }
}