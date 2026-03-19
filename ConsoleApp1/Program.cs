namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> roles = new List<string>
            {
                "admin",
                "guest",
                "confirmed"
            };

            Console.WriteLine($"Starting count: {roles.Count}");

            roles.Add("unconfirmed");

            roles.Remove("guest");

            Console.WriteLine($"Final count: {roles.Count}");
            Console.WriteLine("");
            Console.WriteLine("Roles:");
            foreach (string role in roles)
            {
                Console.WriteLine(role);
            }

            Console.ReadKey();
        }
    }
}
