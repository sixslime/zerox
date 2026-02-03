namespace SixShaded.Wania.Server.Internal.Logical;

internal static class Logger
{
    public static void Warn(params object[] lines)
    {
        Console.WriteLine("[WARNING]");
        Write(lines);
    }

    public static void Info(params object[] lines)
    {
        Console.WriteLine("[INFO]");
        Write(lines);
    }

    private static void Write(object[] lines) => Console.WriteLine(string.Join(Environment.NewLine, lines.Map(x => " " + x)));
}