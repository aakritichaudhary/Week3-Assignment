using System;

namespace Task6
{
    // Task 6 demonstrates try/catch/finally and a custom exception for password validation.
    class Program
    {
        static void Main()
        {
            // Part A: Safe parse with try/catch and finally
            Console.Write("Please enter a number: ");
            string? input = Console.ReadLine();
            try
            {
                if (!int.TryParse(input, out int n))
                    throw new FormatException("Input was not a valid integer.");

                Console.WriteLine($"You entered: {n}");
            }
            catch (FormatException fx)
            {
                Console.WriteLine("Invalid number format: " + fx.Message);
            }
            finally
            {
                Console.WriteLine("Number input step completed.");
            }

            Console.WriteLine();

            // Part B: Password validation using a custom exception
            Console.Write("Enter password (min 6 chars): ");
            string? pwd = Console.ReadLine();
            try
            {
                ValidatePassword(pwd);
                Console.WriteLine("Password is acceptable.");
            }
            catch (PasswordTooShortException pex)
            {
                Console.WriteLine("Password error: " + pex.Message);
            }
        }

        static void ValidatePassword(string? pwd)
        {
            if (string.IsNullOrEmpty(pwd) || pwd.Length < 6)
                throw new PasswordTooShortException("Password must be at least 6 characters long.");
        }
    }

    // Small custom exception type to make error handling explicit
    class PasswordTooShortException : Exception
    {
        public PasswordTooShortException(string message) : base(message) { }
    }
}