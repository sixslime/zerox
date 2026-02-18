namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages;

internal partial class LogicalServer : IAsyncDisposable
{

    private readonly DisposeScopeSource<DisposableResources> _scope;

    private LogicalServer(ServerStartArgs startArgs)
    {
        _scope = new(this, new(startArgs));
        RunningTask = Task.Run(Run);
    }

    private static Exception _disposedException => new ObjectDisposedException("LogicalServer");
    private DisposableResources _resources => __disposableResources ?? throw _disposedException;
    public bool IsRunning => !RunningTask.IsCompleted;
    public Task RunningTask { get; }
    private Guid ConnectClientLogic(IClientBehavior client, DisposableResources res)
    {
        throw new NotImplementedException();
    }
    private bool DisconnectClientLogic(Guid clientId, DisposableResources res)
    {
        throw new NotImplementedException();
    }

    private async Task Run()
    {

    }
    private void SendClientboundMessage(Func<EClientRole, IOption<IClientboundMessage>> messageGenerator)
    {
        throw new NotImplementedException();
    }
    public static LogicalServer StartNew(ServerStartArgs args)
    {
        // TODO: validate
        return new(args);
    }

    public async Task<Guid> ConnectClient(IClientBehavior client)
    {
        using (_scope.Scope(out var res))
        {
            return await res.Sync.Synced(() => ConnectClientLogic(client, res));
        }
    }

    public async Task<bool> DisconnectClient(Guid clientId)
    {
        using (_scope.Scope(out var res))
        {
            return await res.Sync.Synced(() => DisconnectClientLogic(clientId, res));
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_scope.SetDisposed().CheckNone(out var res)) return;
        await res.DisposeAsync();
    }
}