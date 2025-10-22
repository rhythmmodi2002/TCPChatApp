using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Metrics.StartPrinter(() => ClientHandler._clients.Count);

        var server = new ChatServer();
        await server.StartAsync("127.0.0.1", 5000); 

    }
}
