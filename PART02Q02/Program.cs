namespace PART02Q02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BasicAuthenticationService authService = new BasicAuthenticationService();

            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            bool isAuthenticated = authService.AuthenticateUser(username, password);

            if (isAuthenticated)
            {
                Console.WriteLine("Authentication successful!");

                Console.Write("Enter role to check authorization: ");
                string role = Console.ReadLine();

                bool isAuthorized = authService.AuthorizeUser(username, role);

                if (isAuthorized)
                {
                    Console.WriteLine("Authorization successful!");
                }
                else
                {
                    Console.WriteLine("Authorization failed.");
                }
            }
            else
            {
                Console.WriteLine("Authentication failed.");
            }
        }
    }
}
