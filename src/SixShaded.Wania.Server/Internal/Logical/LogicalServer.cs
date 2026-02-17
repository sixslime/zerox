namespace SixShaded.Wania.Server.Internal.Logical;

internal class LogicalServer : IDisposable
{
    private LogicalServer(ServerStartArgs startArgs)
    {

    }

    public static LogicalServer StartNew(ServerStartArgs args)
    {
        // TODO: validate args
        return new(args);
    }
    public void Dispose()
    {
        // TODO release managed resources here
    }
}
