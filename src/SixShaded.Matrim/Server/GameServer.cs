namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Messages.Clientbound;
using Internal;

public class GameServer : IDisposable
{
    // TODO
    public enum EStartError
    { }

    private class DisposableResources
    {
        public required Dictionary<EPlayerSide, IClient> ClientMap { get; set; }
        public required TimerManager Timers { get; set; }
        public required Channel<MessageFromClient> IncomingMessageChannel { get; set; }
        public required GameLogicRunner Game { get; set; }
        public required CancellationTokenSource GameLoopCancellation { get; set; }
    }

    private class ServerMessenger(GameServer server, EPlayerSide side) : IServerMessenger
    {
        private readonly GameServer _server = server;
        private readonly ChannelWriter<MessageFromClient> _channelWriter = server._data.IncomingMessageChannel.Writer;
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

    private class MessageFromClient
    {
        private readonly TaskCompletionSource<IServerResponse> _completionSource = new();
        public required EPlayerSide Sender { get; init; }
        public required IServerboundMessage Message { get; init; }
        public Task<IServerResponse> Response => _completionSource.Task;
        public bool Respond(IServerResponse response) => _completionSource.TrySetResult(response);
    }

    private DisposableResources? __disposableResources;
    private readonly TaskCompletionSource _runningTask;

    private GameServer(GameStartArgs args)
    {
        _runningTask = new();
        __disposableResources =
            new()
            {
                ClientMap = new(2)
                {
                    {
                        EPlayerSide.Blue, args.BluePlayer.Client
                    },
                    {
                        EPlayerSide.Red, args.RedPlayer.Client
                    },
                },
                IncomingMessageChannel =
                    Channel.CreateBounded<MessageFromClient>(
                    new BoundedChannelOptions(30)
                    {
                        AllowSynchronousContinuations = true,
                        SingleReader = false,
                        SingleWriter = false,
                        FullMode = BoundedChannelFullMode.Wait,
                    }),
                Game = new(args),
                Timers = new(),
                GameLoopCancellation = new(),
            };
        Task.Run(Run);
    }

    public Task RunningTask => _runningTask.Task;
    public bool IsActive => __disposableResources is null;
    private DisposableResources _data => __disposableResources ?? throw new ObjectDisposedException("GameServer");

    public static IResult<GameServer, EStartError> StartNew(GameStartArgs args) =>

        // TODO: validate
        new Ok<GameServer, EStartError>(new(args));

    private void SendClientboundMessage(EPlayerSide side, IClientboundMessage message)
    {
        _data.ClientMap[side].RecieveMessageFromServer(message, new ServerMessenger(_data.IncomingMessageChannel.Writer, side));
    }

    private void SendClientboundMessage(Func<EPlayerSide, IClientboundMessage> messageFactory)
    {
        foreach (var side in Iter.Over(EPlayerSide.Blue, EPlayerSide.Red))
        {
            SendClientboundMessage(side, messageFactory(side));
        }
    }
    private async Task Run()
    {

        // game start message:
        SendClientboundMessage(
        side =>
            new GameStartMessage()
            {
                ClientRepresents = side,
                InitialState = _data.Game.InitialState,
            });

        await _data.Game.Initialize();

        while (_data.Game.CurrentPlay.Split(out var currentTurn, out var gameResult))
        {

        }
    }

    private async Task GameLoop()
    {

    }

    private async Task MessageHandlingLoop()
    {

    }

    public void Dispose()
    {
        if (!IsActive) return;
        // TODO
        SendClientboundMessage(_ => new ServerClosingMessage());
        while (_data.IncomingMessageChannel.Reader.TryRead(out var incomingMessage))
        {
            incomingMessage.Respond(new ServerClosed());
        }
        _data.IncomingMessageChannel.Writer.Complete();
        _data.Timers.CancelAllTimers();

        __disposableResources = null;
        _runningTask.SetResult();
    }

}