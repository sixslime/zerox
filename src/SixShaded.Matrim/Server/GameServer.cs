namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Messages.Clientbound;

public class GameServer : IDisposable
{
    public enum EStartError
    { }

    private class DisposableResources
    {
        public required Dictionary<EPlayerSide, IClient> ClientMap { get; set; }
        public required Channel<MessageFromClient> IncomingMessageChannel { get; set; }
        public required GameLogicRunner Game { get; set; }
    }

    private class ServerMessenger(ChannelWriter<MessageFromClient> channelWriter, EPlayerSide side) : IServerMessenger
    {
        private readonly ChannelWriter<MessageFromClient> _channelWriter = channelWriter;
        public EPlayerSide Side { get; } = side;

        async Task<IServerResponse> IServerMessenger.SendMessage(IServerboundMessage message)
        {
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

    private readonly DisposableResources? __disposableResources;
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
                        SingleReader = true,
                        SingleWriter = false,
                        FullMode = BoundedChannelFullMode.Wait,
                    }),
                Game = new(args),
            };
        Task.Run(Run);
    }

    public Task RunningTask => _runningTask.Task;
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

        // message loop:
        await foreach (var incomingMessage in _data.IncomingMessageChannel.Reader.ReadAllAsync())
        {
            var sender = incomingMessage.Sender;
            switch (incomingMessage.Message)
            {
            // unknown message:
            default:
                SendClientboundMessage(
                sender, new UnknownMessageMessage()
                {
                    UnknownMessage = incomingMessage.Message,
                });
                break;
            }
        }
    }
    public void Dispose()
    {
        if (__disposableResources is null) return;
        // TODO
        _runningTask.SetResult();
    }
}