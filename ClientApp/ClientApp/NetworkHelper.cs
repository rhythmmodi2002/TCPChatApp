using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public static class NetworkHelper
{
    // Sends a JSON object to the specified NetworkStream
    public static async Task SendJsonAsync(NetworkStream stream, object message)
    {
        var json = JsonSerializer.Serialize(message);
        var data = Encoding.UTF8.GetBytes(json);
        await stream.WriteAsync(data, 0, data.Length);
    }
}
