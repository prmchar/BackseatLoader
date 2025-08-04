using System;
using KeyAuth;

namespace BackseatLoader
{
    class Program
    {
        static void Main(string[] args)
        {
            var keyAuthApp = new api(
                name: "Prmchar's Application",
                ownerid: "wLlln0lgm8",
                secret: "", // For API v1.3+ no secret needed
                version: "1.0"
            );

            Console.WriteLine("Enter your license key:");
            string key = Console.ReadLine();

            var response = keyAuthApp.license(key);

            if (response.success)
            {
                Console.WriteLine("Key accepted! Loading...");
                // Place loader logic here
            }
            else
            {
                Console.WriteLine("Invalid key: " + response.message);
                Environment.Exit(0);
            }

            Console.ReadLine();
        }
    }
}