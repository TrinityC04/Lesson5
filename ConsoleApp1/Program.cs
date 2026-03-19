namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 10, 25, 7, 42, 18, 30 };

            Console.Write("Enter a number to search for: ");
            int searchNumber = int.Parse(Console.ReadLine());

            int index = FindPositionInArray(numbers, searchNumber);

            if (index == -1)
            {
                Console.WriteLine("The number was not found in the array.");
            }
            else
            {
                Console.WriteLine($"The number was found at index {index}.");
            }

        }

        static int FindPositionInArray(int[] arr, int search)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == search)
                {
                    return i;
                }
            }
            return -1;
        }

    }
}
