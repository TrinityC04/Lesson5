namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int[] numbers = { 23, 5, 87, 12, 45, 3, 99, 34 };

            int highest = numbers[0];
            int lowest = numbers[0];

            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > highest)
                {
                    highest = numbers[i];
                }

                if (numbers[i] < lowest)
                {
                    lowest = numbers[i];
                }
            }

            Console.WriteLine($"Largest number: {highest}");
            Console.WriteLine($"Smallest number: {lowest}");
        }
    }
}
