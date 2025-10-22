using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading.Tasks;

public class ClientHandler
{
    public static ConcurrentDictionary<string, TcpClient> _clients = new();
    private static Dictionary<string, string> _credentials = new()
    {
        { "user1", "pass1" },
        { "user2", "pass2" },
        { "user3", "pass3" }
    };

    public async Task HandleClientAsync(TcpClient client)
    {
        var stream = client.GetStream();
        var buffer = new byte[4096];
        string? username = null;

        try
        {
            int bytes = await stream.ReadAsync(buffer);
            var loginReq = JsonDocument.Parse(Encoding.UTF8.GetString(buffer, 0, bytes)).RootElement;

            if (loginReq.GetProperty("type").GetString() != "LOGIN_REQ")
                throw new Exception("Invalid first packet");

            string u = loginReq.GetProperty("username").GetString()!;
            string p = loginReq.GetProperty("password").GetString()!;

            if (!_credentials.ContainsKey(u) || _credentials[u] != p)
            {
                await Utils.SendJsonAsync(stream, new { type = "LOGIN_RESP", ok = false, reason = "Invalid credentials" });
                client.Close();
                return;
            }

            username = u;
            _clients[u] = client;  
            await Utils.SendJsonAsync(stream, new { type = "LOGIN_RESP", ok = true });
            Console.WriteLine($"{u} logged in");

      
            while (client.Connected)
            {
                bytes = await stream.ReadAsync(buffer);
                if (bytes == 0) break;  

                string msg = Encoding.UTF8.GetString(buffer, 0, bytes);
                JsonElement json;

                try
                {
                    json = JsonDocument.Parse(msg).RootElement;
                }
                catch (JsonException)
                {
                    Console.WriteLine("Received invalid JSON. Closing connection.");
                    break;
                }

                var messageProcessor = new MessageProcessor(username);
                await messageProcessor.ProcessMessageAsync(json, stream);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            if (username != null)
            {
                _clients.TryRemove(username, out _);
                Console.WriteLine($"{username} disconnected");
            }
            client.Close();
        }
    }
}
