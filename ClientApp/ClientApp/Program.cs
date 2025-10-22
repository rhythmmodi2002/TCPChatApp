using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.Write("Username: ");
        string username = Console.ReadLine()!;
        Console.Write("Password: ");
        string password = Console.ReadLine()!;

        var client = new Client();
        bool isLoggedIn = await client.LoginAsync(username, password);

        if (!isLoggedIn)
        {
            Console.WriteLine("Login failed. Please check your credentials.");
            return;
        }

        Console.WriteLine("Login successful. You can now chat!");
        await client.StartChatAsync();
    }
}
