namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;

public class GameServer : IDisposable
{
    // TODO
    public enum EStartError
    { }
    
    private const string TURN_TIMER_ID = "turn";
    private const string DRAW_TIMER_ID = "draw";
    private const string UNDO_TIMER_ID = "undo";
    private abstract record EGameAction
    {
        public required TurnCode TurnCode { get; init; }
        public sealed record DoTurn : EGameAction
        {
            public required TurnSnapshot NewTurn { get; init; }
            public required bool Passed { get; init; } = false;
        }
        public sealed record EndGame : EGameAction
        {
            public required GameEndSnapshot Snapshot { get; init; }
        }
        public sealed record UndoTurn : EGameAction;
    }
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

    private class MessageFromClient
    {
        private readonly TaskCompletionSource<IServerResponse> _completionSource = new();
        public required EPlayerSide Sender { get; init; }
        public required IServerboundMessage Message { get; init; }
        public Task<IServerResponse> Response => _completionSource.Task;
        public bool Respond(IServerResponse response) => _completionSource.TrySetResult(response);
    }

    private readonly TaskCompletionSource _runningTask;
    private DisposableResources? __disposableResources;

    private GameServer(GameStartArgs args)
    {
        _runningTask = new();
        __disposableResources =
            new()
            {
                ClientMap =
                    new(2)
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
                GameActionChannel = 
                    Channel.CreateUnbounded<EGameAction>(new()
                    {
                        SingleReader = true,
                        SingleWriter = false,
                        AllowSynchronousContinuations = true,
                    }),
                Game = new(args),
                Timers = new(),
                DisposeCancellation = new(),
                UndoRequests = new(),
                DrawRequests = new(),
                TimeoutDurations = args.TimeoutDurations,
            };
        Task.Run(Run);
    }

    public Task RunningTask => _runningTask.Task;
    public bool IsActive => __disposableResources is null;
    private DisposableResources _data => __disposableResources ?? throw new ObjectDisposedException("GameServer");

    public static IResult<GameServer, EStartError> StartNew(GameStartArgs args) =>

        // TODO: validate
        new Ok<GameServer, EStartError>(new(args));

    private void SendClientboundMessage(EPlayerSide side, IClientboundMessage message) => _data.ClientMap[side].RecieveMessageFromServer(message, new ServerMessenger(this, side));

    private void SendClientboundMessage(Func<EPlayerSide, IClientboundMessage> messageFactory)
    {
        foreach (var side in Iter.Over(EPlayerSide.Blue, EPlayerSide.Red)) { SendClientboundMessage(side, messageFactory(side)); }
    }

    private async Task Run()
    {
        // game start message:
        SendClientboundMessage(
        side =>
            new GameStartMessage
            {
                ClientRepresents = side,
                InitialState = _data.Game.InitialState,
            });
        await _data.Game.Initialize();
        try
        {
            // WhenAny used here to catch exceptions in any thread.
            await Task.WhenAny(
            [
                GameLoop(),
                MessageHandlingLoop(),
            ]);
        }
        catch (TaskCanceledException e)
        {
            if (e.CancellationToken != _data.DisposeCancellation.Token)
            {
                Dispose();
                throw;
            }
        }
        Dispose();
    }

    private async Task GameLoop()
    {
        var actionReader = _data.GameActionChannel.Reader;

        bool gameLoop = true;
        while (gameLoop)
        {
            var currentTurn = _data.Game.CurrentPlay;

            // create turn timeout:
            if (_data.TimeoutDurations.Turn.NullToNone().Check(out var timeoutDuration))
            {
                _ = _data.Timers.CancelTimer(TURN_TIMER_ID);
                _ = _data.Timers.AddTimer(
                TURN_TIMER_ID, new()
                {
                    Duration = timeoutDuration ?? throw new UnreachableException(),
                    Data = currentTurn.TurnCode,
                    Action =
                        async turnCodeObj =>
                        {
                            var turnCode = (TurnCode)turnCodeObj!;
                            EGameAction action =
                                (await _data.Game.MakePassiveTurn()).Split(out var passedTurn, out var gameEnd)
                                    ? new EGameAction.DoTurn()
                                    {
                                        NewTurn = passedTurn,
                                        Passed = true,
                                        TurnCode = turnCode,
                                    }
                                    : new EGameAction.EndGame()
                                    {
                                        TurnCode = turnCode,
                                        Snapshot = gameEnd,
                                    };
                            await _data.GameActionChannel.Writer.WriteAsync(action, _data.DisposeCancellation.Token);
                        },
                });
            }

            // send turn start message:
            SendClientboundMessage(
            _ =>
                new TurnStartMessage()
                {
                    TurnCode = currentTurn.TurnCode,
                    Timeout = _data.Timers.GetTimer(TURN_TIMER_ID).RemapAs(x => x.EndTime),
                });

            // await game actions:
            while (await actionReader.WaitToReadAsync(_data.DisposeCancellation.Token))
            {
                var action = await actionReader.ReadAsync(_data.DisposeCancellation.Token);
                if (!action.TurnCode.Equals(currentTurn.TurnCode))
                {
                    Logger.Warn("Game loop recieved an action with an incorrect turn code: " + action);
                    continue;
                }
                switch (action)
                {
                // new turn:
                case EGameAction.DoTurn newTurn:
                    if (!_data.Game.TryAppendTurn(newTurn.NewTurn)) throw new("Invalid turn appended to game (this shouldve been validated beforehand).");
                    if (newTurn.Passed) Logger.Info("TURN PASSED.");
                    SendClientboundMessage(
                    _ =>
                        new TurnEndMessage()
                        {
                            Selections = newTurn.NewTurn.PreviousSelections,
                            TurnCode = currentTurn.TurnCode,
                        });
                    break;
                
                // end game:
                case EGameAction.EndGame gameEnd:
                    gameLoop = false;
                    SendClientboundMessage(
                    _ =>
                        new TurnEndMessage()
                        {
                            TurnCode = gameEnd.TurnCode,
                            Selections = gameEnd.Snapshot.Selections,
                        });
                    SendClientboundMessage(
                    _ =>
                        new GameEndMessage()
                        {
                            Result = gameEnd.Snapshot.Result,
                        });
                    break;

                // undo turn:
                case EGameAction.UndoTurn undo:
                    if (!_data.Game.TryUndoTurn()) throw new("Invalid turn undone (this shouldve been validated beforehand).");
                    SendClientboundMessage(_ =>
                    new TurnUndoneMessage()
                    {
                        UndoneTurnCode = undo.TurnCode,
                    });
                    break;
                }
            }
        }
    }

    private async Task MessageHandlingLoop()
    {
        var messageReader = _data.IncomingMessageChannel.Reader;
        while (await messageReader.WaitToReadAsync(_data.DisposeCancellation.Token))
        {
            var incoming = await messageReader.ReadAsync(_data.DisposeCancellation.Token);
            switch (incoming.Message)
            {
            case Messages.Serverbound.DoTurn.DoTurnMessage message:
                break;
            }
        }
    }

    public void Dispose()
    {
        if (!IsActive) return;

        SendClientboundMessage(_ => new ServerClosingMessage());
        while (_data.IncomingMessageChannel.Reader.TryRead(out var incomingMessage)) { incomingMessage.Respond(new ServerClosed()); }

        _data.DisposeCancellation.Cancel();
        _data.IncomingMessageChannel.Writer.Complete();
        _data.GameActionChannel.Writer.Complete();
        _data.Timers.CancelAllTimers();
        _data.DisposeCancellation.Dispose();
        _runningTask.SetResult();
        __disposableResources = null;
    }
}