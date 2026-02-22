namespace SixShaded.Wania.Server.Internal.Logical;

using System.Diagnostics;
using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages;
using Serverbound = Shared.Messages.Serverbound;
using Responses = Shared.Messages.ServerResponses;

internal partial class LogicalServer : IAsyncDisposable
{
    public static readonly IReadOnlyList<EPlayerSide> PLAYER_SIDES =
    [
        EPlayerSide.Blue,
        EPlayerSide.Red
    ];

    public static LogicalServer StartNew(ServerStartArgs args) =>

        // TODO: validate
        new(args);

    public Task RunningTask { get; }
    public ServerStartArgs StartArgs { get; }
    public bool IsRunning => !RunningTask.IsCompleted;
    private readonly ClientManager _clientManager;
    private readonly DisposeScopeSource _disposeScopeSource;
    private readonly EServerPhase _serverPhase;
    private readonly MessageHandler _messageHandler;
    private readonly Queue<ClientManager.IClientHandle> _playQueue;
    private readonly SyncedExecutor _sync;
    private readonly TimerManager _timers;
    private DisposeScopeSource.ScopeLock _disposeScope => _disposeScopeSource.Scope;

    private LogicalServer(ServerStartArgs startArgs)
    {
        StartArgs = startArgs;
        _disposeScopeSource = new(this);
        _timers = new();
        _sync = new();
        _clientManager =
            new()
            {
                ServerboundMessageHandler = RecieveServerboundMessage,
            };
        _playQueue = new();
        _serverPhase =
            new EServerPhase.WaitingForPlayers
            {
                ConnectedPlayers = new(PLAYER_SIDES.Count),
            };
        _messageHandler = new(this);
        RunningTask = Task.Run(Run);
    }

    public Task<Guid> ConnectClient(IClientBehavior client)
    {
        using (_disposeScope) { return _sync.WaitFor(() => _clientManager.ConnectClient(client)); }
    }

    public Task<bool> DisconnectClient(Guid clientId)
    {
        using (_disposeScope) { return _sync.WaitFor(() => _clientManager.DisconnectClient(clientId)); }
    }

    public async ValueTask DisposeAsync()
    {
        if (!_disposeScopeSource.SetDisposed()) return;
        await _sync.DisposeAsync();
        _clientManager.Dispose();
        _timers.CancelAllTimers();
        await _timers.DisposeAsync();
    }

    private Task<IServerResponse> RecieveServerboundMessage(ClientManager.IClientHandle client, IServerboundMessage message) => _sync.WaitFor(() => _messageHandler.HandleServerboundMessage(client, message));

    private void TransitionToPregame()
    {

    }

    private void TransitionToInGame()
    {

    }
    private async Task Run()
    { }
}