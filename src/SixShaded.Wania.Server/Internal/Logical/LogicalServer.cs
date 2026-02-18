namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages;

internal partial class LogicalServer : IAsyncDisposable
{
    private readonly TimerManager _timers;
    private readonly FZORunner _gameRunner;
    private readonly Dictionary<Guid, ClientConnection> _clientConnections;
    private readonly SyncedExecutor _sync;
    private readonly DisposeScopeSource _disposeScopeSource;
    private DisposeScopeSource.ScopeLock _disposeScope => _disposeScopeSource.Scope;

    private LogicalServer(ServerStartArgs startArgs)
    {
        _timers = new();
        _clientConnections = new();
        //_gameRunner = TODO
        _sync = new();
        _disposeScopeSource = new(this);
        RunningTask = Task.Run(Run);
    }

    public bool IsRunning => !RunningTask.IsCompleted;
    public Task RunningTask { get; }
    private Guid ConnectClientAction(IClientBehavior client)
    {
        throw new NotImplementedException();
    }
    private bool DisconnectClientAction(Guid clientId)
    {
        throw new NotImplementedException();
    }

    private async Task Run()
    {

    }
    private void SendClientboundMessageAction(Func<EClientRole, IOption<IClientboundMessage>> messageGenerator)
    {

    }

    private async Task<IServerResponse> RespondToServerboundMessage(EClientRole clientRole, IServerboundMessage message)
    {

    }
    public static LogicalServer StartNew(ServerStartArgs args)
    {
        // TODO: validate
        return new(args);
    }

    public async Task<Guid> ConnectClient(IClientBehavior client)
    {
        using (_disposeScope)
        {
            return await _sync.Synced(() => ConnectClientAction(client));
        }
    }

    public async Task<bool> DisconnectClient(Guid clientId)
    {
        using (_disposeScope)
        {
            return await _sync.Synced(() => DisconnectClientAction(clientId));
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposeScopeSource.SetDisposed()) return;
        await _sync.DisposeAsync();
        _timers.CancelAllTimers();
        await _timers.DisposeAsync();
    }
}