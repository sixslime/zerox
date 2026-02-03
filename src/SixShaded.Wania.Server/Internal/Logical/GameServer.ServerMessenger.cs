namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
using SixShaded.Wania.Shared.Messages;
using SixShaded.Wania.Shared.Messages.ServerErrorResponses;

partial class GameServer
{
    private class ServerMessenger(GameServer server, EPlayerSide side) : IServerMessenger
    {
        private readonly ChannelWriter<MessageFromClient> _channelWriter = server._data.IncomingMessageChannel.Writer;
        private readonly GameServer _server = server;
        public EPlayerSide Side { get; } = side;

        async Task<IServerResponse> IServerMessenger.SendMessage(IServerboundMessage message)
        {
            if (!_server.IsActive) return new ServerClosed();
            var messageObj =
                new MessageFromClient
                {
                    Sender = Side,
                    Message = message,
                };
            await _channelWriter.WriteAsync(messageObj);
            return await messageObj.Response;
        }
    }
}