using System;

namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number between 1 and 7: ");
            if (!int.TryParse(Console.ReadLine(), out int day) || day < 1 || day > 7)
            {
                Console.WriteLine("Invalid input! Please enter a number between 1 and 7.");
                return;
            }

            // Use an array to map number to day name — compact and easy to maintain
            string[] days = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
            Console.WriteLine(days[day - 1]);
        }
    }
}