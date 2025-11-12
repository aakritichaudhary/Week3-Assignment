namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ops = new NullOperations();

            Console.Write("Enter a username (or press Enter to simulate none): ");
            string? input = Console.ReadLine();

            Console.WriteLine("Display name: " + ops.GetDisplayName(input));
            Console.WriteLine("Is missing: " + ops.IsMissing(input));

            string? mutable = input;
            string ensured = ops.EnsureUserName(ref mutable);
            Console.WriteLine("Ensured username: " + ensured);
            Console.WriteLine("Name length: " + ops.GetNameLength(mutable));
        }
    }
}