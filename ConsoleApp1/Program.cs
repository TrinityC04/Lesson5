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

            roles[0] = "admin_user";
            roles[1] = "guest_user";
            roles[2] = "confirmed_user";

            Console.WriteLine("Updated roles:");
            foreach (string role in roles)
            {
                Console.WriteLine(role);
            }

        }
    }
}
