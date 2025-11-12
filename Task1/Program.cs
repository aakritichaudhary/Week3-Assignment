namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Simple interactive calculator for Task 1
            var calc = new Operator();

            Console.WriteLine("Task 1 — Simple Calculator\n");
            int a = ReadInt("Enter first integer: ");
            int b = ReadInt("Enter second integer: ");

            Console.WriteLine($"{a} + {b} = {calc.Add(a, b)}");
            Console.WriteLine($"{a} - {b} = {calc.Subtract(a, b)}");
            Console.WriteLine($"{a} * {b} = {calc.Multiply(a, b)}");

            try
            {
                Console.WriteLine($"{a} / {b} = {calc.Divide(a, b):F3}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine($"{a} is {(calc.IsEven(a) ? "Even" : "Odd")}");
        }
        
        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (int.TryParse(input, out int value)) return value;
                Console.WriteLine("Invalid integer. Please try again.");
            }
        }
    }
}