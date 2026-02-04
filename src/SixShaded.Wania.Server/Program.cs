namespace SixShaded.Wania.Server;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();

        int port = new Random().Next(5002, 6000);
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("WANIA SERVER HOSTING ON PORT: " + port);
        app.MapGet("/wania", () => "Hello World!");
        app.Run($"http://localhost:{port}");
    }

}
