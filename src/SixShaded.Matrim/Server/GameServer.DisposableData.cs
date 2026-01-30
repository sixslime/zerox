namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;
using Messages.ServerErrorResponses;
public partial class GameServer
{
    private sealed class DisposableData : IDisposable
    {
        public required Dictionary<EPlayerSide, ClientConnection> ClientMap { get; set; }
        public required TimerManager Timers { get; set; }
        public required Channel<MessageFromClient> IncomingMessageChannel { get; set; }
        public required Channel<EGameAction> GameActionChannel { get; set; }
        public required GameLogicRunner Game { get; set; }

        /// <summary>
        /// First Option is whether requests are available this turn, second is whether there exists a currently pending one.
        /// </summary>
        public required IOption<IOption<WithTimeout<ConcurrentDictionary<EPlayerSide, NoVal>>>> UndoRequests { get; set; }
        /// <summary>
        /// First Option is whether requests are available this turn, second is whether there exists a currently pending one.
        /// </summary>
        public required IOption<IOption<WithTimeout<ConcurrentDictionary<EPlayerSide, NoVal>>>> DrawRequests { get; set; }
        public required GameStartArgs.TimeoutDurationArgs TimeoutDurations { get; set; }

        public void Dispose()
        {
            while (IncomingMessageChannel.Reader.TryRead(out var incomingMessage)) { incomingMessage.Respond(new ServerClosed()); }
            IncomingMessageChannel.Writer.Complete();
            GameActionChannel.Writer.Complete();
            _ = Timers.CancelAllTimers();
        }
    }
}