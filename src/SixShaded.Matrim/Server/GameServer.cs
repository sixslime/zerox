namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using Messages.ServerErrorResponses;
using PendingRequest = WithTimeout<HashSet<EPlayerSide>>;

public sealed partial class GameServer : IDisposable
{
    // TODO
    public enum EStartError
    { }

    private const string TURN_TIMER_ID = "turn";
    private const string DRAW_TIMER_ID = "draw";
    private const string UNDO_TIMER_ID = "undo";
    private readonly CancellationTokenSource _disposeCancellation;
    private readonly TaskCompletionSource _runningTask;
    private DisposableData? __disposableData;

    private GameServer(GameStartArgs args)
    {
        _runningTask = new();
        _disposeCancellation = new();
        __disposableData = new(this, args);
        _ = Task.Run(Run);
    }

    private CancellationToken _disposeToken => _disposeCancellation.Token;
    public Task RunningTask => _runningTask.Task;
    public bool IsActive => __disposableData is null;
    private DisposableData _data => __disposableData ?? throw new ObjectDisposedException("GameServer");

    public static IResult<GameServer, EStartError> StartNew(GameStartArgs args) =>

        // TODO: validate args
        new Ok<GameServer, EStartError>(new(args));

    public void DoRequestDraw(EPlayerSide requestingSide)
    {
        // request already pending:
        if (_data.PendingDraw.Expect("should be validated beforehand.").Check(out var pendingRequest))
        {
            pendingRequest.Value.Add(requestingSide);
        }
        // start new pending request:
        else
        {
            var timeoutOpt = _data.TimeoutDurations.DrawRequest.NullToNone().RemapAs(x => x!.Value);
            pendingRequest =
                new PendingRequest()
                {
                    Timeout = timeoutOpt.RemapAs(duration => DateTime.Now + duration),
                    Value = [requestingSide],
                };
            if (timeoutOpt.Check(out var timeoutDuration))
            {
                _ = _data.Timers.AddTimer(DRAW_TIMER_ID, new()
                {
                    Data = null,
                    Duration = timeoutDuration,
                    Action =
                        _ =>
                        {
                            DenyPendingDrawRequest(new None<EPlayerSide>());
                            return Task.CompletedTask;
                        },
                });
            }
        }

        // update request:
        _data.PendingDraw = pendingRequest.AsSome().AsSome();

        // send client message:
        SendClientboundMessage(
        _ =>
            new DrawRequestedMessage()
            {
                TurnCode = _data.Game.CurrentPlay.TurnCode,
                InitiatingSide = requestingSide,
                Timeout = pendingRequest.Timeout,
            });
    }

    public void DoRequestUndo(EPlayerSide requestingSide)
    {
        // request already pending:
        if (_data.PendingUndo.Expect("should be validated beforehand.").Check(out var pendingRequest))
        {
            pendingRequest.Value.Add(requestingSide);
        }
        // start new pending request:
        else
        {
            var timeoutOpt = _data.TimeoutDurations.UndoRequest.NullToNone().RemapAs(x => x!.Value);
            pendingRequest =
                new PendingRequest()
                {
                    Timeout = timeoutOpt.RemapAs(duration => DateTime.Now + duration),
                    Value = [requestingSide],
                };
            if (timeoutOpt.Check(out var timeoutDuration))
            {
                _ = _data.Timers.AddTimer(UNDO_TIMER_ID, new()
                {
                    Data = null,
                    Duration = timeoutDuration,
                    Action =
                        _ =>
                        {
                            DenyPendingUndoRequest(new None<EPlayerSide>());
                            return Task.CompletedTask;
                        },
                });
            }
        }

        // update request:
        _data.PendingUndo = pendingRequest.AsSome().AsSome();

        // send client message:
        SendClientboundMessage(
        _ =>
            new UndoRequestedMessage()
            {
                TurnCode = _data.Game.CurrentPlay.TurnCode,
                InitiatingSide = requestingSide,
                Timeout = pendingRequest.Timeout,
            });
    }

    private void SendClientboundMessage(EPlayerSide side, IClientboundMessage message) => _data.ClientMap[side].Client.RecieveMessageFromServer(message);

    private void SendClientboundMessage(Func<EPlayerSide, IClientboundMessage> messageFactory)
    {
        foreach (var side in Iter.Over(EPlayerSide.Blue, EPlayerSide.Red)) { SendClientboundMessage(side, messageFactory(side)); }
    }

    private async Task Run()
    {
        // initialize clients:
        foreach (var connection in _data.ClientMap.Values) { connection.Client.Initialize(connection.Messenger); }

        // game start message:
        SendClientboundMessage(
        side =>
            new GameStartMessage
            {
                ClientRepresents = side,
                InitialState = _data.Game.InitialState,
            });
        _ = await _data.Game.Initialize();
        try
        {
            // WhenAny used here to catch exceptions in any thread.
            _ =
                await Task.WhenAny(
                [
                    GameLoop(),
                    MessageHandlingLoop(),
                ]);
        }
        catch (TaskCanceledException e)
        {
            if (e.CancellationToken != _disposeToken)
            {
                Dispose();
                throw;
            }
        }
        Dispose();
    }

    private async Task MessageHandlingLoop()
    {
        var messageReader = _data.IncomingMessageChannel.Reader;
        while (await messageReader.WaitToReadAsync(_disposeToken))
        {
            var incoming = await messageReader.ReadAsync(_disposeToken);
            var currentTurn = _data.Game.CurrentPlay;
            switch (incoming.Message)
            {
            case Messages.Serverbound.SyncData.SyncDataMessage:
                incoming.Respond(GetSyncData());
                break;
            case Messages.Serverbound.DoTurn.DoTurnMessage info:
                if (!info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Messages.Serverbound.DoTurn.Responses.IncorrectTurnCode());
                    break;
                }
                if ((await _data.Game.TryMakeTurn(info.Selections)).CheckNone(out var turnResult))
                {
                    incoming.Respond(new Messages.Serverbound.DoTurn.Responses.InvalidSelections());
                    break;
                }
                EGameAction action =
                    turnResult.Split(out var newTurn, out var gameEnd)
                        ? new EGameAction.DoTurn
                        {
                            NewTurn = newTurn,
                            TurnCode = info.TurnCode,
                            Passed = false,
                        }
                        : new EGameAction.EndGame
                        {
                            Snapshot = gameEnd,
                            TurnCode = info.TurnCode,
                        };
                incoming.Respond(new Messages.Serverbound.DoTurn.Responses.Success());
                await SendAndAwaitGameAction(action);
                break;
            case Messages.Serverbound.Forfeit.ForfeitMessage info:
                if (!info.Force && !info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Messages.Serverbound.DoTurn.Responses.IncorrectTurnCode());
                    break;
                }
                incoming.Respond(new Messages.Serverbound.Forfeit.Responses.Success());
                DoForfeit(incoming.Sender);
                break;
            case Messages.Serverbound.RequestDraw.RequestDrawMessage info:
                if (!info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Messages.Serverbound.RequestDraw.Responses.IncorrectTurnCode());
                    break;
                }
                if (!_data.PendingDraw.Check(out var reqAvailable))
                {
                    incoming.Respond(new Messages.Serverbound.RequestDraw.Responses.AlreadyDeniedThisTurn());
                    break;
                }
                if (reqAvailable.Check(out var requests) && requests.Value.Contains(incoming.Sender))
                {
                    incoming.Respond(new Messages.Serverbound.RequestDraw.Responses.RequestAlreadyPending());
                    break;
                }
                incoming.Respond(new Messages.Serverbound.RequestDraw.Responses.Success());
                DoRequestDraw(incoming.Sender);
                break;
            default:
                incoming.Respond(new UnknownMessageType());
                break;
            }
        }
    }

    private async Task GameLoop()
    {
        var actionReader = _data.GameActionChannel.Reader;
        bool gameLoop = true;
        TurnSnapshot? currentTurn = null;
        while (gameLoop)
        {
            // do turn start if CurrentPlay is updated:
            if (currentTurn != _data.Game.CurrentPlay)
            {
                DoTurnStart();
                currentTurn = _data.Game.CurrentPlay;
            }

            // listen for next game action:
            if (!await actionReader.WaitToReadAsync(_disposeToken))
                return;
            try
            {
                var action = await actionReader.ReadAsync(_disposeToken);
                if (!action.TurnCode.Equals(currentTurn.TurnCode))
                {
                    Logger.Warn("Game loop recieved an action with an incorrect turn code: " + action);
                    continue;
                }
                switch (action)
                {
                case EGameAction.DoTurn newTurn:
                    if (newTurn.Passed) Logger.Info("TURN PASSED");
                    DoTurnEnd(newTurn.NewTurn);
                    break;
                case EGameAction.EndGame gameEnd:
                    gameLoop = false;
                    SendClientboundMessage(
                    _ =>
                        new TurnEndMessage
                        {
                            TurnCode = gameEnd.TurnCode,
                            Selections = gameEnd.Snapshot.Selections,
                        });
                    SendClientboundMessage(
                    _ =>
                        new GameEndMessage
                        {
                            Result =
                                new EGameResult.Completed
                                {
                                    TurnHistory = _data.Game.TurnHistoryArray(),
                                    Completion = gameEnd.Snapshot.Result,
                                },
                        });
                    break;
                case EGameAction.UndoTurn undo:
                    if (!_data.Game.TryUndoTurn()) throw new("Invalid turn undone (this shouldve been validated beforehand).");
                    SendClientboundMessage(
                    _ =>
                        new TurnUndoneMessage
                        {
                            UndoneTurnCode = undo.TurnCode,
                        });
                    break;
                default:
                    throw new NotSupportedException();
                }
            }
            finally { await _data.GameActionAckChannel.Writer.WriteAsync(true, _disposeToken); }
        }
    }

    private async Task SendAndAwaitGameAction(EGameAction action)
    {
        await _data.GameActionChannel.Writer.WriteAsync(action, _disposeToken);
        await _data.GameActionAckChannel.Reader.WaitToReadAsync(_disposeToken);
        _ = await _data.GameActionAckChannel.Reader.ReadAsync(_disposeToken);
    }

    private static bool IsAllPlayers(IEnumerable<EPlayerSide> players)
    {
        var remainingPlayers =
            new HashSet<EPlayerSide>
            {
                EPlayerSide.Blue,
                EPlayerSide.Red,
            };
        foreach (var player in players)
        {
            remainingPlayers.Remove(player);
            if (remainingPlayers.Count == 0) return true;
        }
        return false;
    }

    private Messages.Serverbound.SyncData.Responses.Ok GetSyncData() =>
        new()
        {
            TurnHistory = _data.Game.TurnHistoryArray(),
            DrawRequests =
                _data.PendingDraw.RemapAs(
                x =>
                    x.RemapAs(
                    y =>
                        new WithTimeout<EPlayerSide[]>
                        {
                            Value = y.Value.ToArray(),
                            Timeout = y.Timeout,
                        })),
            UndoRequests =
                _data.PendingUndo.RemapAs(
                x =>
                    x.RemapAs(
                    y =>
                        new WithTimeout<EPlayerSide[]>
                        {
                            Value = y.Value.ToArray(),
                            Timeout = y.Timeout,
                        })),
        };

    private void DenyPendingDrawRequest(IOption<EPlayerSide> denyingSide)
    {
        _ = _data.Timers.CancelTimer(DRAW_TIMER_ID);
        if (_data.PendingDraw.Check(out var drawRequestable) && drawRequestable.IsSome())
        {
            SendClientboundMessage(
            _ =>
                new DrawDeniedMessage
                {
                    DenyingSide = denyingSide,
                });
        }
        _data.PendingDraw = _data.PendingDraw.None();
    }

    private void DenyPendingUndoRequest(IOption<EPlayerSide> denyingSide)
    {
        _ = _data.Timers.CancelTimer(UNDO_TIMER_ID);
        if (_data.PendingDraw.Check(out var undoRequestable) && undoRequestable.IsSome())
        {
            SendClientboundMessage(
            _ =>
                new UndoDeniedMessage
                {
                    DenyingSide = denyingSide,
                });
        }
        _data.PendingUndo = _data.PendingUndo.None();
    }

    private void DoTurnEnd(TurnSnapshot newTurn)
    {
        var currentTurn = _data.Game.CurrentPlay;
        DenyPendingDrawRequest(currentTurn.TurnCode.PlayingSide.AsSome());
        DenyPendingUndoRequest(currentTurn.TurnCode.PlayingSide.AsSome());

        // turn end message:
        SendClientboundMessage(
        _ =>
            new TurnEndMessage
            {
                Selections = newTurn.PreviousSelections,
                TurnCode = currentTurn.TurnCode,
            });

        // append turn:
        if (!_data.Game.TryAppendTurn(newTurn)) throw new("Invalid turn appended to game (this shouldve been validated beforehand).");
    }

    private void DoTurnStart()
    {
        var currentTurn = _data.Game.CurrentPlay;

        // open draw/undo requests:
        _data.PendingDraw = new None<PendingRequest>().AsSome();
        _data.PendingUndo = new None<PendingRequest>().AsSome();

        // create turn timeout:
        if (_data.TimeoutDurations.Turn.NullToNone().Check(out var timeoutDuration))
        {
            _ = _data.Timers.CancelTimer(TURN_TIMER_ID);
            _ =
                _data.Timers.AddTimer(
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
                                    ? new EGameAction.DoTurn
                                    {
                                        NewTurn = passedTurn,
                                        Passed = true,
                                        TurnCode = turnCode,
                                    }
                                    : new EGameAction.EndGame
                                    {
                                        TurnCode = turnCode,
                                        Snapshot = gameEnd,
                                    };
                            await SendAndAwaitGameAction(action);
                        },
                });
        }

        // send turn start message:
        SendClientboundMessage(
        _ =>
            new TurnStartMessage
            {
                TurnCode = currentTurn.TurnCode,
                Timeout = _data.Timers.GetTimer(TURN_TIMER_ID).RemapAs(x => x.EndTime),
            });
    }

    private void DoForfeit(EPlayerSide forfeitingSide)
    {
        // TODO
    }

    public void Dispose()
    {
        if (!IsActive) return;
        SendClientboundMessage(_ => new ServerClosingMessage());
        _disposeCancellation.Cancel();
        _data.Dispose();
        _disposeCancellation.Dispose();
        _runningTask.SetResult();
        __disposableData = null;
    }
}