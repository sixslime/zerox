namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;

public partial class GameServer
{
    private record ClientConnection
    {
        public required IClient Client { get; init; }
        public required ServerMessenger Messenger { get; init; }
    }
}