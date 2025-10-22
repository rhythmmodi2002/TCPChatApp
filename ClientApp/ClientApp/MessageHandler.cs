using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;

public static class MessageHandler
{
    public static async Task SendDirectMessageAsync(NetworkStream stream, string to, string message)
    {
        var dmMessage = new { type = "DM", to, msg = message };
        await NetworkHelper.SendJsonAsync(stream, dmMessage);
    }

    public static async Task SendMultiMessageAsync(NetworkStream stream, string[] users, string message)
    {
        var multiMessage = new { type = "MULTI", to = users, msg = message };
        await NetworkHelper.SendJsonAsync(stream, multiMessage);
    }

    public static async Task SendBroadcastMessageAsync(NetworkStream stream, string message)
    {
        var broadcastMessage = new { type = "BROADCAST", msg = message };
        await NetworkHelper.SendJsonAsync(stream, broadcastMessage);
    }
}
