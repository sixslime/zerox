namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;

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
                    Side = Side,
                    Message = message,
                };
            await _channelWriter.WriteAsync(messageObj);
            return await messageObj.Response;
        }
    }

    private class MessageFromClient
    {
        private readonly TaskCompletionSource<IServerResponse> _completionSource = new();
        public required EPlayerSide Side { get; init; }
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

    private void SendClientboundMessage(IClientboundMessage message, EPlayerSide side)
    {
        _data.ClientMap[side].RecieveMessageFromServer(message, new ServerMessenger(_data.IncomingMessageChannel.Writer, side));
    }

    private async Task Run()
    {

    }
    public void Dispose()
    {
        if (__disposableResources is null) return;
        // TODO
        _runningTask.SetResult();
    }
}