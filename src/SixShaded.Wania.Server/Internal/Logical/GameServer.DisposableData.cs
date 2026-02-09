namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages.ServerResponses;
using PendingRequest = Shared.MessageData.InGame.WithTimeout<HashSet<Shared.MessageData.EPlayerSide>>;

partial class GameServer
{
    private sealed class DisposableData(GameServer server, GameStartArgs args) : IDisposable
    {
        public Dictionary<EPlayerSide, ClientConnection> ClientMap { get; set; } =
            new(2)
            {
                {
                    EPlayerSide.Blue, new()
                    {
                        Client = args.BlueInfo.Client,
                        Messenger = new(server, EPlayerSide.Blue),
                    }
                },
                {
                    EPlayerSide.Red, new()
                    {
                        Client = args.RedInfo.Client,
                        Messenger = new(server, EPlayerSide.Red),
                    }
                },
            };

        public TimerManager Timers { get; set; } = new();

        public Channel<MessageFromClient> IncomingMessageChannel { get; set; } =
            Channel.CreateBounded<MessageFromClient>(
            new BoundedChannelOptions(30)
            {
                AllowSynchronousContinuations = true,
                SingleReader = false,
                SingleWriter = false,
                FullMode = BoundedChannelFullMode.Wait,
            });

        public Channel<EGameAction> GameActionChannel { get; set; } =
            Channel.CreateBounded<EGameAction>(
            new BoundedChannelOptions(1)
            {
                SingleReader = true,
                SingleWriter = true,
                AllowSynchronousContinuations = true,
            });

        public Channel<bool> GameActionAckChannel { get; set; } =
            Channel.CreateBounded<bool>(
            new BoundedChannelOptions(1)
            {
                AllowSynchronousContinuations = true,
                SingleWriter = true,
                SingleReader = true,
            });

        public GameLogicRunner Game { get; set; } = new(args);
        public GameStartArgs.TimeoutDurationArgs TimeoutDurations { get; set; } = args.TimeoutDurations;

        /// <summary>
        ///     First Option is whether requests are available this turn, second is whether there exists a currently pending one.
        /// </summary>
        public IOption<IOption<PendingRequest>> PendingUndo { get; set; } = new None<PendingRequest>().AsSome();

        /// <summary>
        ///     First Option is whether requests are available this turn, second is whether there exists a currently pending one.
        /// </summary>
        public IOption<IOption<PendingRequest>> PendingDraw { get; set; } = new None<PendingRequest>().AsSome();

        public void Dispose()
        {
            while (IncomingMessageChannel.Reader.TryRead(out var incomingMessage)) { incomingMessage.Respond(new ServerClosed()); }
            IncomingMessageChannel.Writer.Complete();
            GameActionChannel.Writer.Complete();
            _ = Timers.CancelAllTimers();
        }
    }
}