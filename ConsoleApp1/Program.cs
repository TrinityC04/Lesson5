namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, int> userCounts = new Dictionary<string, int>();

            userCounts.Add("admin_user", 1);
            userCounts.Add("confirmed_user", 10);
            userCounts.Add("unconfirmed_user", 3);

            if (userCounts.ContainsKey("admin_user"))
            {
                Console.WriteLine($"Admin count: {userCounts["admin_user"]}");
            }

            userCounts["admin_user"] = 5;

            Console.WriteLine($"Updated admin count: {userCounts["admin_user"]}");
            Console.WriteLine($"Total entries: {userCounts.Count}");

            Console.ReadKey();
        }
    }
}
