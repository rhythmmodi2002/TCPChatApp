using System.Diagnostics;

public static class Metrics
{
    public static long TotalMessages = 0;
    public static DateTime Start = DateTime.UtcNow;

   
    public static void StartPrinter(Func<int> onlineUsersProvider)
    {
        Task.Run(async () =>
        {
            long last = 0;
            while (true)
            {
                await Task.Delay(10000);
                long now = TotalMessages;
                double rate = (now - last) / 5.0;
                last = now;
                Console.WriteLine($"[METRICS] Online={onlineUsersProvider()}");
            }
        });
    }

}
