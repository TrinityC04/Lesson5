namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();

            while (true)
            {
                Console.Write("Enter a name (blank to finish): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    break;
                }

                names.Add(input.Trim());
            }

            Console.WriteLine();

            if (names.Count == 0)
            {
                
            }
            else if (names.Count == 1)
            {
                Console.WriteLine($"{names[0]} likes your post");
            }
            else if (names.Count == 2)
            {
                Console.WriteLine($"{names[0]} and {names[1]} like your post");
            }
            else
            {
                int othersCount = names.Count - 2;
                Console.WriteLine($"{names[0]}, {names[1]} and {othersCount} others like your post");
            }

        }
    }
}
