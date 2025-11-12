namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Please enter your age: ");
            string? input = Console.ReadLine();

            if (!int.TryParse(input, out int age))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
                return;
            }

            // Use a switch expression to classify the age
            string category = age switch
            {
                < 0 => "Invalid age",
                < 13 => "You are a child.",
                < 19 => "You are a teenager.",
                _ => "You are an adult."
            };

            Console.WriteLine(category);
        }
    }
}