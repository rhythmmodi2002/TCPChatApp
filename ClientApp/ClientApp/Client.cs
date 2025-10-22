using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class Client
{
    private TcpClient _tcpClient;
    private NetworkStream _networkStream;

    public Client()
    {
        _tcpClient = new TcpClient();
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        try
        {
            await _tcpClient.ConnectAsync("127.0.0.1", 5000); 
            _networkStream = _tcpClient.GetStream();

            var loginReq = new { type = "LOGIN_REQ", username, password };
            await NetworkHelper.SendJsonAsync(_networkStream, loginReq);

            var buffer = new byte[4096];
            int bytesRead = await _networkStream.ReadAsync(buffer);
            var loginResp = JsonDocument.Parse(Encoding.UTF8.GetString(buffer, 0, bytesRead)).RootElement;

            return loginResp.GetProperty("ok").GetBoolean();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during login: {ex.Message}");
            return false;
        }
    }

    public async Task StartChatAsync()
    {
        _ = Task.Run(() => ReceiveMessagesAsync());

        while (true)
        {
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input)) continue;
            if (input == "/exit") break;

            var parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) continue;

            string cmd = parts[0].ToLower();

            switch (cmd)
            {
                case "dm":
                    if (parts.Length < 3) continue;
                    await MessageHandler.SendDirectMessageAsync(_networkStream, parts[1], parts[2]);
                    break;

                case "multi":
                    if (parts.Length < 3) continue;
                    var users = parts[1].Split(',');
                    await MessageHandler.SendMultiMessageAsync(_networkStream, users, parts[2]);
                    break;

                case "broadcast":
                    {
                        if (parts.Length < 2)
                            continue;

                        string bmsg = string.Join(' ', parts.Skip(1)); 
                        await MessageHandler.SendBroadcastMessageAsync(_networkStream, bmsg);
                        break;
                    }


                default:
                    Console.WriteLine("Unknown command.");
                    break;
            }
        }

        _tcpClient.Close(); 
    }

    private async Task ReceiveMessagesAsync()
    {
        var buffer = new byte[4096];
        while (true)
        {
            try
            {
                int bytesRead = await _networkStream.ReadAsync(buffer);
                if (bytesRead == 0) break;

                var json = JsonDocument.Parse(Encoding.UTF8.GetString(buffer, 0, bytesRead)).RootElement;
                string from = json.GetProperty("from").GetString()!;
                string msg = json.GetProperty("msg").GetString()!;
                string type = json.GetProperty("type").GetString()!;
                Console.WriteLine($"\n[{type}] {from}: {msg}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error receiving message: {ex.Message}");
                break;
            }
        }
    }
}
