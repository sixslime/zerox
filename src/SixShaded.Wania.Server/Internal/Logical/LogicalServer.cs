namespace SixShaded.Wania.Server.Internal.Logical;

using System.Diagnostics;
using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages;
using Serverbound = Shared.Messages.Serverbound;
using Responses = Shared.Messages.ServerResponses;
internal partial class LogicalServer : IAsyncDisposable
{
    private const int PLAYERS_REQUIRED = 2;
    private readonly TimerManager _timers;
    private readonly EServerPhase _serverPhase;
    private readonly SyncedExecutor _sync;
    private readonly MessageHandler _messageHandler;
    private readonly ClientManager _clientManager;
    private readonly DisposeScopeSource _disposeScopeSource;
    private readonly Queue<ClientManager.IClientHandle> _playQueue;
    private DisposeScopeSource.ScopeLock _disposeScope => _disposeScopeSource.Scope;

    private LogicalServer(ServerStartArgs startArgs)
    {
        _disposeScopeSource = new(this);
        _timers = new();
        _sync = new();
        _clientManager =
            new()
            {
                ServerboundMessageHandler = RecieveServerboundMessage,
            };
        _playQueue = new(5);
        _serverPhase =
            new EServerPhase.WaitingForPlayers
            {
                ConnectedPlayers = new(2),
            };
        _messageHandler = new(this);
        RunningTask = Task.Run(Run);
    }

    public bool IsRunning => !RunningTask.IsCompleted;
    public Task RunningTask { get; }
    private async Task Run()
    {

    }

    private Task<IServerResponse> RecieveServerboundMessage(ClientManager.IClientHandle client, IServerboundMessage message) => _sync.WaitFor(() => _messageHandler.HandleServerboundMessage(client, message));

    public static LogicalServer StartNew(ServerStartArgs args)
    {
        // TODO: validate
        return new(args);
    }

    public Task<Guid> ConnectClient(IClientBehavior client)
    {
        using (_disposeScope)
        {
            return _sync.WaitFor(() => _clientManager.ConnectClient(client));
        }
    }

    public Task<bool> DisconnectClient(Guid clientId)
    {
        using (_disposeScope)
        {
            return _sync.WaitFor(() => _clientManager.DisconnectClient(clientId));
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposeScopeSource.SetDisposed()) return;
        await _sync.DisposeAsync();
        _clientManager.Dispose();
        _timers.CancelAllTimers();
        await _timers.DisposeAsync();
    }
}