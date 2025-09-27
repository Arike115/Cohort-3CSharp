internal class Program
{
    private static async Task Main(string[] args)
    {
        await LongProcess();
        await ShortProcess();

      
    }
    //asyncrous
    static async Task LongProcess()
    {
        Console.WriteLine("long process started");
        Thread.Sleep(4000);
        Console.WriteLine("long process completed");

    }
    static Task ShortProcess()
    {
        Console.WriteLine("short process started");
        Console.WriteLine("short process completed");
        return Task.CompletedTask;
    }
}