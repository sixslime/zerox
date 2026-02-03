namespace SixShaded.Wania.Server.Internal;

public partial class GameServer
{
    private record ClientConnection
    {
        public required IClient Client { get; init; }
        public required ServerMessenger Messenger { get; init; }
    }
}