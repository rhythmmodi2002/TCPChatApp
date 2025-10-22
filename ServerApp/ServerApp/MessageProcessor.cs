using System;
using System.Diagnostics;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class MessageProcessor
{
    private readonly string _username;

    private static long totalMessages = 0;
    private static readonly object logLock = new();

    private static void LogMessage(string from, string to, string type, string msg, long latencyMs)
    {
        Interlocked.Increment(ref totalMessages);
        lock (logLock)
        {
            Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss}] {from} -> {to} [{type}] " +
                $"({Encoding.UTF8.GetByteCount(msg)} bytes, {latencyMs} ms, total {totalMessages})"
            );
        }
    }

    public MessageProcessor(string username)
    {
        _username = username;
    }


public async Task ProcessMessageAsync(JsonElement json, NetworkStream stream)
{
    string type = json.GetProperty("type").GetString()!;
    var sw = Stopwatch.StartNew();

    string to = "";
    string raw = json.GetRawText();

    switch (type)
    {
        case "DM":
            to = json.GetProperty("to").GetString()!;
            await HandleDirectMessageAsync(json, stream);
            break;

        case "MULTI":
            to = string.Join(",", json.GetProperty("to").EnumerateArray().Select(x => x.GetString()));
            await HandleMultiMessageAsync(json, stream);
            break;

        case "BROADCAST":
            to = "ALL";
            await HandleBroadcastMessageAsync(json, stream);
            break;

        default:
            await Utils.SendJsonAsync(stream, new { type = "ERROR", msg = "Invalid message type" });
            return;
    }

    sw.Stop();
    LogMessage(_username, to, type, raw, sw.ElapsedMilliseconds);
}

private async Task HandleDirectMessageAsync(JsonElement json, NetworkStream stream)
    {
        string to = json.GetProperty("to").GetString()!;
        string msg = json.GetProperty("msg").GetString()!;
        if (ClientHandler._clients.TryGetValue(to, out var toClient))
            await Utils.SendJsonAsync(toClient.GetStream(), new { from = _username, type = "DM", msg });
        else
            await Utils.SendJsonAsync(stream, new { type = "ERROR", msg = "User not found" });
    }

    private async Task HandleMultiMessageAsync(JsonElement json, NetworkStream stream)
    {
        var users = json.GetProperty("to").EnumerateArray().Select(x => x.GetString()!).ToList();
        string msg = json.GetProperty("msg").GetString()!;
        foreach (var user in users)
        {
            if (ClientHandler._clients.TryGetValue(user, out var client))
                await Utils.SendJsonAsync(client.GetStream(), new { from = _username, type = "MULTI", msg });
        }
    }

    private async Task HandleBroadcastMessageAsync(JsonElement json, NetworkStream stream)
    {
        string msg = json.GetProperty("msg").GetString()!;
        foreach (var kv in ClientHandler._clients)
        {
            if (kv.Key != _username)
                await Utils.SendJsonAsync(kv.Value.GetStream(), new { from = _username, type = "BROADCAST", msg });
        }
    }
}
