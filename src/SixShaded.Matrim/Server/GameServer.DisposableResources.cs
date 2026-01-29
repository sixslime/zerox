namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;

public partial class GameServer : IDisposable
{
    private class DisposableResources
    {
        public required Dictionary<EPlayerSide, IClient> ClientMap { get; set; }
        public required TimerManager Timers { get; set; }
        public required Channel<MessageFromClient> IncomingMessageChannel { get; set; }
        public required Channel<EGameAction> GameActionChannel { get; set; }
        public required GameLogicRunner Game { get; set; }
        public required CancellationTokenSource DisposeCancellation { get; set; }
        // using full concurrent datastructures is def overkill, but it makes usage intuitive.
        // also theres no ConcurrentHashSet so.
        public required ConcurrentDictionary<EPlayerSide, NoVal> UndoRequests { get; set; }
        public required ConcurrentDictionary<EPlayerSide, NoVal> DrawRequests { get; set; }
        public required GameStartArgs.TimeoutDurationArgs TimeoutDurations { get; set; }
    }

}