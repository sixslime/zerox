namespace SixShaded.Wania.Server.Internal.Logical;

using System.Diagnostics;
using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages;
using Serverbound = Shared.Messages.Serverbound;
using Responses = Shared.Messages.ServerResponses;
internal partial class LogicalServer : IAsyncDisposable
{
    private readonly TimerManager _timers;
    private readonly EServerPhase _serverPhase;
    private readonly SyncedExecutor _sync;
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
        RunningTask = Task.Run(Run);
    }

    public bool IsRunning => !RunningTask.IsCompleted;
    public Task RunningTask { get; }
    private async Task Run()
    {

    }

    private Task<IServerResponse> RecieveServerboundMessage(ClientManager.IClientHandle client, IServerboundMessage message) => _sync.WaitFor(() => HandleServerboundMessageAction(client, message));

    private IServerResponse HandleServerboundMessageAction(ClientManager.IClientHandle client, IServerboundMessage message)
    {
        switch (client.Role)
        {
        case EClientRoleInternal.NotAssigned:
            switch (message)
            {
            case Serverbound.RoleAssignment.RequestPlayerMessage m:
                switch (_serverPhase)
                {
                case EServerPhase.WaitingForPlayers waiting:
                    client.Role =
                        waiting.ConnectedPlayers.Count switch
                        {
                            0 => EClientRoleInternal.BluePlayer,
                            1 => EClientRoleInternal.RedPlayer,
                            _ => EClientRoleInternal.Spectator,
                        };
                    if (client.Role != EClientRoleInternal.Spectator) waiting.ConnectedPlayers.Add(client);
                    Debug.Assert(waiting.ConnectedPlayers.Count <= 2);
                    if (waiting.ConnectedPlayers.Count == 2) StartPreGameAction();
                    return ClientAssignedResponse(client, client.Role == EClientRoleInternal.Spectator);
                default:
                    client.Role = EClientRoleInternal.Spectator;
                    return ClientAssignedResponse(client, true);
                }
            case Serverbound.RoleAssignment.RequestSpectatorMessage m:
                client.Role = EClientRoleInternal.Spectator;
                return ClientAssignedResponse(client, false);
            }
            break;
        }
        throw new NotImplementedException();
    }

    private Responses.RoleAssignment.Assigned ClientAssignedResponse(ClientManager.IClientHandle client, bool putInQueue)
    {
        Debug.Assert(client.Role != EClientRoleInternal.NotAssigned);
        if (putInQueue)
        {
            Debug.Assert(client.Role == EClientRoleInternal.Spectator);
            _playQueue.Enqueue(client);
        }
        return new()
        {
            ClientRole = GetClientRoleData(client, putInQueue ? (_playQueue.Count - 1).AsSome() : new None<int>()).Unwrap()
        };
    }
    private void StartPreGameAction()
    {
        throw new NotImplementedException();
    }
    private IOption<EClientRole> GetClientRoleData(ClientManager.IClientHandle client, IOption<int>? knownPositionInQueue = null)
    {
        return client.Role switch
        {
            EClientRoleInternal.NotAssigned => new None<EClientRole>(),
            EClientRoleInternal.BluePlayer => new EClientRole.Player()
            {
                Side = EPlayerSide.Blue,
            }.AsSome(),
            EClientRoleInternal.RedPlayer => new EClientRole.Player()
            {
                Side = EPlayerSide.Red,
            }.AsSome(),
            EClientRoleInternal.Spectator => new EClientRole.Spectator()
            {
                PositionInQueue = knownPositionInQueue ?? _playQueue.Enumerate().FirstMatch(x => x.value == client).RemapAs(x => x.index)
            }.AsSome(),
            _ => throw new NotSupportedException(),
        };
    }
    private Responses.SyncData.Sync FormSyncDataResponse(ClientManager.IClientHandle client)
    {
        throw new NotImplementedException();
    }
    private Responses.SyncConfig.Sync FormSyncConfigResponse()
    {
        throw new NotImplementedException();
    }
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