namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData;
using Shared.Messages;
/// <summary>
///     Not thread safe, assumed all interaction is synced.
/// </summary>
internal class ClientManager : IDisposable
{
    public interface IClientHandle
    {
        public IOption<EClientRole> Role { get; set; }
    }

    private class ConnectedClient : IClientHandle
    {
        public required IClientBehavior Client { get; set; }
        public required ServerConnection Connection { get; init; }

        public void Disconnect()
        {
            if (!Connection.IsActive) return;
            Connection.IsActive = false;
            Client.OnDisconnect();
        }

        public required IOption<EClientRole> Role { get; set; }
    }

    private class ServerConnection(ClientManager parent, Guid clientId) : IServerConnection
    {
        private readonly Guid _clientId = clientId;
        private readonly ClientManager _parent = parent;
        public bool IsActive { get; set; } = true;
        public void Disconnect() => _parent.DisconnectClient(_clientId);
        public Task<IServerResponse> SendMessage(IServerboundMessage message) => _parent.RecieveServerboundMessageFromConnection(_clientId, message);
    }

    private readonly Dictionary<Guid, ConnectedClient> _clientMap;
    private readonly DisposeScopeSource _disposeScope;

    public ClientManager()
    {
        _clientMap = new();
        _disposeScope = new(this);
    }

    public required Func<IClientHandle, IServerboundMessage, Task<IServerResponse>> ServerboundMessageHandler { get; init; }

    public IEnumerable<IClientHandle> GetClients() => _clientMap.Values;
    public Guid ConnectClient(IClientBehavior client)
    {
        using (_disposeScope.Scope)
        {
            var guid = Guid.NewGuid();
            var connection = new ServerConnection(this, guid);
            _clientMap[guid] =
                new()
                {
                    Client = client,
                    Role = new None<EClientRole>(),
                    Connection = connection,
                };
            client.OnConnect(connection);
            return guid;
        }
    }

    public bool DisconnectClient(Guid clientId)
    {
        using (_disposeScope.Scope)
        {
            if (!_clientMap.Remove(clientId, out var connectedClient)) return false;
            connectedClient.Disconnect();
            return true;
        }
    }

    public void SendClientboundMessage(Func<EClientRole, IOption<IClientboundMessage>> messageGenerator)
    {
        using (_disposeScope.Scope)
        {
            foreach (var connectedClient in _clientMap.Values)
            {
                if (connectedClient.Role.CheckNone(out var role) || messageGenerator(role).CheckNone(out var message)) continue;
                connectedClient.Client.RecieveMessage(message);
            }
        }
    }

    private Task<IServerResponse> RecieveServerboundMessageFromConnection(Guid clientId, IServerboundMessage message)
    {
        if (!_clientMap.TryGetValue(clientId, out var connectedClient)) return Task.FromResult<IServerResponse>(new ConnectionClosed());
        return ServerboundMessageHandler(connectedClient, message);
    }

    public void Dispose()
    {
        if (!_disposeScope.SetDisposed()) return;
        foreach (var connectedClient in _clientMap.Values) { connectedClient.Disconnect(); }
        _clientMap.Clear();
    }
}