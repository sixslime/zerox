namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData;
using Shared.Messages;
using Shared.Messages.ServerResponses;

internal partial class LogicalServer
{
    /// <summary>
    /// Not thread safe, assumed all interaction is synced.
    /// </summary>
    private class ClientManager
    {
        private Dictionary<Guid, ConnectedClient> _clientMap;
        private DisposeScopeSource _scope;
        public required Func<IClientHandle, IServerboundMessage, Task<IServerResponse>> ServerboundMessageHandler { get; init; }
        public ClientManager()
        {
            _clientMap = new();
            _scope = new(this);
        }

        public Guid ConnectClient(IClientBehavior client)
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

        private Task<IServerResponse> RecieveServerboundMessageFromConnection(Guid clientId, IServerboundMessage message)
        {
            if (!_clientMap.TryGetValue(clientId, out var connectedClient)) return Task.FromResult<IServerResponse>(new ConnectionClosed());
            return ServerboundMessageHandler(connectedClient, message);
        }
        public bool DisconnectClient(Guid clientId)
        {
            if (!_clientMap.Remove(clientId, out var connectedClient)) return false;
            connectedClient.Connection.IsActive = false;
            connectedClient.Client.OnDisconnect();
            return true;
        }
        public void SendClientboundMessage(Func<EClientRole, IOption<IClientboundMessage>> messageGenerator)
        {
            foreach (var connectedClient in _clientMap.Values)
            {
                if (connectedClient.Role.CheckNone(out var role) || messageGenerator(role).CheckNone(out var message)) continue;
                connectedClient.Client.RecieveMessage(message);
            }
        }

        public interface IClientHandle
        {
            public IOption<EClientRole> Role { get; set; }
        }
        private class ConnectedClient : IClientHandle
        {
            public required IClientBehavior Client { get; set; }
            public required IOption<EClientRole> Role { get; set; }
            public required ServerConnection Connection { get; init; }
        }

        private class ServerConnection(ClientManager parent, Guid clientId) : IServerConnection
        {
            private readonly ClientManager _parent = parent;
            private readonly Guid _clientId = clientId;
            public bool IsActive { get; set; } = true;
            public void Disconnect() => _parent.DisconnectClient(_clientId);
            public Task<IServerResponse> SendMessage(IServerboundMessage message) => _parent.RecieveServerboundMessageFromConnection(_clientId, message);
        }
    }
}
