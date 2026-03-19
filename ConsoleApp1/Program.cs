namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> numbers = new List<int>();

            while (numbers.Count < 5)
            {
                Console.Write("Enter a number: ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int number))
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                    continue;
                }

                if (numbers.Contains(number))
                {
                    Console.WriteLine("Duplicate number. Please enter a unique number.");
                    continue;
                }

                numbers.Add(number);
            }

            numbers.Sort();

            Console.WriteLine();
            Console.WriteLine("Sorted unique numbers:");
            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }

        }
    }
}
