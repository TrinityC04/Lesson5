namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> numbers = new List<int> { 10, 99, 25, 99, 42, 99, 7 };

            for (int i = numbers.Count - 1; i >= 0; i--)
            {
                if (numbers[i] == 99)
                {
                    numbers.RemoveAt(i);
                }
            }

            Console.WriteLine("Final list:");
            foreach (int number in numbers)
            {
                Console.WriteLine(number);
            }

        }
    }
}
