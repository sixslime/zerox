namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;

internal partial class LogicalServer : IDisposable
{

    private DisposableResources? __disposableResources;

    private LogicalServer(ServerStartArgs startArgs)
    {
        __disposableResources = new(startArgs);
    }

    private static Exception _disposedException => new ObjectDisposedException("LogicalServer");
    private DisposableResources _resources => __disposableResources ?? throw _disposedException;
    public bool IsRunning => __disposableResources is not null;

    public static LogicalServer StartNew(ServerStartArgs args) =>

        // TODO: validate args
        new(args);

    public async Task SyncedExecutor()
    {
        var reader = _resources.SyncChannel.Reader;
        await foreach (var action in reader.ReadAllAsync().ConfigureAwait(false)) { await action(); }
    }

    public Guid ConnectClient(IClientBehavior client)
    {
        if (!IsRunning) throw _disposedException;
        throw new NotImplementedException();
    }

    public bool DisconnectClient(Guid clientId)
    {
        if (!IsRunning) throw _disposedException;
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        _resources.Dispose();
        __disposableResources = null;
    }
}