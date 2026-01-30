namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;

public partial class GameServer
{
    private class DisposableData
    {
        public required Dictionary<EPlayerSide, ClientConnection> ClientMap { get; set; }
        public required TimerManager Timers { get; set; }
        public required Channel<MessageFromClient> IncomingMessageChannel { get; set; }
        public required Channel<EGameAction> GameActionChannel { get; set; }
        public required GameLogicRunner Game { get; set; }

        // using full concurrent datastructures is def overkill, but it makes usage intuitive.
        // also theres no ConcurrentHashSet so.
        public required IOption<WithTimeout<ConcurrentDictionary<EPlayerSide, NoVal>>> UndoRequests { get; set; }
        public required IOption<WithTimeout<ConcurrentDictionary<EPlayerSide, NoVal>>> DrawRequests { get; set; }
        public required GameStartArgs.TimeoutDurationArgs TimeoutDurations { get; set; }
    }
}