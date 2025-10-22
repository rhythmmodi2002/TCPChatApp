using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

public class ChatServer
{
    private TcpListener _listener;
    private readonly ClientHandler _clientHandler;

    public ChatServer()
    {
        _clientHandler = new ClientHandler();
    }

    public async Task StartAsync(string ipAddress, int port)
    {
        _listener = new TcpListener(IPAddress.Parse(ipAddress), port);
        _listener.Start();
        Console.WriteLine($"Server started on {ipAddress}:{port}");

        while (true)
        {
            var client = await _listener.AcceptTcpClientAsync();
            _ = _clientHandler.HandleClientAsync(client);  
        }
    }
}
