namespace SixShaded.Wania.Server.Internal.Logical;

using System.Diagnostics;
using Shared.Messages.Clientbound.InGame;
using Shared.Messages.Serverbound.InGame;
using Shared.Messages.ServerResponses;
using Shared.Messages.ServerResponses.InGame;
using Shared.Messages.ServerResponses.InGame.DenyDraw;
using Shared.Messages.ServerResponses.InGame.DenyUndo;
using Shared.Messages.ServerResponses.InGame.DoTurn;
using Shared.Messages.ServerResponses.InGame.RequestUndo;
using SixShaded.Wania.Shared.Messages;
using SixShaded.Wania.Shared.Messages.Clientbound;
using AlreadyDeniedThisTurn = Shared.Messages.ServerResponses.InGame.RequestDraw.AlreadyDeniedThisTurn;
using PendingRequest = WithTimeout<HashSet<EPlayerSide>>;
using RequestAlreadyPending = Shared.Messages.ServerResponses.InGame.RequestDraw.RequestAlreadyPending;
using Serverbound = Shared.Messages.Serverbound;
internal sealed partial class GameServer : IDisposable
{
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

    internal static IResult<GameServer, EStartGameError> StartNew(GameStartArgs args)
    {
        foreach (var player in Iter.Over(args.BlueInfo, args.RedInfo))
        {
            if (__CheckIndexError(player.Player.AbilitySelections, StandardRegistry.ABILITIES.Count, EStartGameError.InvalidIndexFound.EIndexType.Ability).Check(out var ierr1)) return ierr1;
            if (__CheckIndexError(player.Player.PassiveSelections, StandardRegistry.PASSIVES.Count, EStartGameError.InvalidIndexFound.EIndexType.Passive).Check(out var ierr2)) return ierr2!;
        }
        if (__CheckIndexError([args.ArenaSelection], StandardRegistry.ARENAS.Count, EStartGameError.InvalidIndexFound.EIndexType.Arena).Check(out var ierr3)) return ierr3!;
        if (__CheckIndexError(args.GameModifierSelections, StandardRegistry.GAME_MODIFIERS.Count, EStartGameError.InvalidIndexFound.EIndexType.GameModifier).Check(out var ierr4)) return ierr4!;
        return new Ok<GameServer, EStartGameError>(new(args));
        IOption<IErr<GameServer, EStartGameError>> __CheckIndexError(IEnumerable<int> checks, int registryCount, EStartGameError.InvalidIndexFound.EIndexType type)
        {
            return checks.FirstMatch(i => i >= registryCount)
                .RemapAs(
                invalidIndex =>
                    new Err<GameServer, EStartGameError>(
                    new EStartGameError.InvalidIndexFound
                    {
                        Value = invalidIndex,
                        MaxValue = registryCount - 1,
                        Type = type,
                    }));
        }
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

            // DEV: this switch can/should probably be standardized in some way.
            switch (incoming.Message)
            {
            case Serverbound.SyncDataMessage:
                incoming.Respond(GetSyncData(incoming.Sender));
                break;
            case DoTurnMessage info:
                if (!info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Serverbound.DoTurn.Responses.IncorrectTurnCode());
                    break;
                }
                if ((await _data.Game.TryMakeTurn(info.Selections)).CheckNone(out var turnResult))
                {
                    incoming.Respond(new InvalidSelections());
                    break;
                }
                incoming.Respond(new Serverbound.DoTurn.Responses.Success());
                await SendAndAwaitGameAction(
                new EGameAction.DoTurn
                {
                    TurnCode = currentTurn.TurnCode,
                    NewTurn = turnResult,
                    Passed = false,
                });
                break;
            case ForfeitMessage info:
                if (!info.Force && !info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Serverbound.DoTurn.Responses.IncorrectTurnCode());
                    break;
                }
                incoming.Respond(new Serverbound.Forfeit.Responses.Success());
                await SendAndAwaitGameAction(
                new EGameAction.Forfeit
                {
                    Forfeiter = incoming.Sender,
                    TurnCode = currentTurn.TurnCode,
                });
                break;
            case RequestDrawMessage info:
                if (!info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Serverbound.RequestDraw.Responses.IncorrectTurnCode());
                    break;
                }
                if (!_data.PendingDraw.Check(out var drawReq))
                {
                    incoming.Respond(new AlreadyDeniedThisTurn());
                    break;
                }
                if (drawReq.Check(out var pendingDraw) && pendingDraw.Value.Contains(incoming.Sender))
                {
                    incoming.Respond(new RequestAlreadyPending());
                    break;
                }
                incoming.Respond(new Serverbound.RequestDraw.Responses.Success());
                RequestDraw(incoming.Sender);
                break;
            case RequestUndoMessage info:
                if (!info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Serverbound.RequestUndo.Responses.IncorrectTurnCode());
                    break;
                }
                if (!_data.PendingUndo.Check(out var undoReq))
                {
                    incoming.Respond(new Shared.Messages.ServerResponses.InGame.RequestUndo.AlreadyDeniedThisTurn());
                    break;
                }
                if (undoReq.Check(out var pendingUndo) && pendingUndo.Value.Contains(incoming.Sender))
                {
                    incoming.Respond(new Shared.Messages.ServerResponses.InGame.RequestUndo.RequestAlreadyPending());
                    break;
                }
                if (!_data.Game.TryUndoTurn(true).IsSome())
                {
                    incoming.Respond(new CannotUndoFirstTurn());
                    break;
                }
                incoming.Respond(new Serverbound.RequestUndo.Responses.Success());
                await RequestUndo(incoming.Sender);
                break;
            case DenyDrawMessage info:
                if (!info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new Serverbound.DenyDraw.Responses.IncorrectTurnCode());
                    break;
                }
                if (!_data.PendingDraw.Press().IsSome())
                {
                    incoming.Respond(new NoDrawRequested());
                    break;
                }
                incoming.Respond(new Success());
                DenyPendingDrawRequest(incoming.Sender.AsSome());
                break;
            case DenyUndoMessage info:
                if (!info.TurnCode.Equals(currentTurn.TurnCode))
                {
                    incoming.Respond(new IncorrectTurnCode());
                    break;
                }
                if (!_data.PendingDraw.Press().IsSome())
                {
                    incoming.Respond(new NoUndoRequested());
                    break;
                }
                incoming.Respond(new Serverbound.DenyUndo.Responses.Success());
                DenyPendingUndoRequest(incoming.Sender.AsSome());
                break;
            case IInGameMessage:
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
                case EGameAction.DoTurn turn:
                    if (turn.Passed) Logger.Info("TURN PASSED");
                    if (turn.NewTurn.Split(out var newTurn, out var gameEnd)) { DoTurnEnd(newTurn); }
                    else
                    {
                        DoGameCompletion(gameEnd);
                        gameLoop = false;
                    }
                    break;
                case EGameAction.UndoTurn undo:
                    DoUndo();
                    gameLoop = false;
                    break;
                case EGameAction.DrawGame draw:
                    DoDraw();
                    gameLoop = false;
                    break;
                case EGameAction.Forfeit forfeit:
                    DoForfeit(forfeit.Forfeiter);
                    gameLoop = false;
                    break;
                default:
                    throw new NotSupportedException();
                }
            }
            finally
            {
                // send acknowledgement (for SendAndAwaitGameAction() implementation):
                await _data.GameActionAckChannel.Writer.WriteAsync(true, _disposeToken);
            }
        }
    }

    private async Task SendAndAwaitGameAction(EGameAction action)
    {
        await _data.GameActionChannel.Writer.WriteAsync(action, _disposeToken);
        _ = await _data.GameActionAckChannel.Reader.WaitToReadAsync(_disposeToken);
        _ = await _data.GameActionAckChannel.Reader.ReadAsync(_disposeToken);
    }

    private async Task RequestUndo(EPlayerSide requestingSide)
    {
        var currentTurn = _data.Game.CurrentPlay;

        // request already pending:
        if (_data.PendingUndo.Expect("should be validated beforehand.").Check(out var pendingRequest)) { _ = pendingRequest.Value.Add(requestingSide); }

        // start new pending request:
        else
        {
            var timeoutOpt = _data.TimeoutDurations.UndoRequest.NullToNone().RemapAs(x => x!.Value);
            pendingRequest =
                new()
                {
                    Timeout = timeoutOpt.RemapAs(duration => DateTime.Now + duration),
                    Value = [requestingSide],
                };
            if (timeoutOpt.Check(out var timeoutDuration))
            {
                _ =
                    _data.Timers.AddTimer(
                        UNDO_TIMER_ID, new()
                        {
                            Data = null,
                            Duration = timeoutDuration,
                            Action =
                                _ =>
                                {
                                    DenyPendingUndoRequest(new None<EPlayerSide>());
                                    return Task.CompletedTask;
                                },
                        })
                        .ExpectOk("there should not be an existing timer.");
            }
        }

        // update request:
        _data.PendingUndo = pendingRequest.AsSome().AsSome();

        // send client message:
        SendClientboundMessage(
        _ =>
            new UndoRequestedMessage
            {
                TurnCode = currentTurn.TurnCode,
                InitiatingSide = requestingSide,
                Timeout = pendingRequest.Timeout,
            });

        // check if request fulfilled:
        if (IsAllPlayers(pendingRequest.Value))
        {
            await SendAndAwaitGameAction(
            new EGameAction.UndoTurn
            {
                TurnCode = currentTurn.TurnCode,
            });
            SendClientboundMessage(
            _ =>
                new TurnUndoneMessage
                {
                    UndoneTurnCode = currentTurn.TurnCode,
                });
        }
    }

    private void RequestDraw(EPlayerSide requestingSide)
    {
        // request already pending:
        if (_data.PendingDraw.Expect("should be validated beforehand.").Check(out var pendingRequest)) { _ = pendingRequest.Value.Add(requestingSide); }

        // start new pending request:
        else
        {
            var timeoutOpt = _data.TimeoutDurations.DrawRequest.NullToNone().RemapAs(x => x!.Value);
            pendingRequest =
                new()
                {
                    Timeout = timeoutOpt.RemapAs(duration => DateTime.Now + duration),
                    Value = [requestingSide],
                };
            if (timeoutOpt.Check(out var timeoutDuration))
            {
                _ =
                    _data.Timers.AddTimer(
                        DRAW_TIMER_ID, new()
                        {
                            Data = null,
                            Duration = timeoutDuration,
                            Action =
                                _ =>
                                {
                                    DenyPendingDrawRequest(new None<EPlayerSide>());
                                    return Task.CompletedTask;
                                },
                        })
                        .ExpectOk("there should not be an existing timer.");
            }
        }

        // update request:
        _data.PendingDraw = pendingRequest.AsSome().AsSome();

        // send client message:
        SendClientboundMessage(
        _ =>
            new DrawRequestedMessage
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
            _ = remainingPlayers.Remove(player);
            if (remainingPlayers.Count == 0) return true;
        }
        return false;
    }

    private Serverbound.SyncData.Responses.Ok GetSyncData(EPlayerSide forSide) =>
        new()
        {
            ClientPlayerSide = forSide,
            TurnHistory = _data.Game.TurnHistoryArray(),
            UndoneTurns = _data.Game.UndoneTurns.ToArr(),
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
        if (!_data.Game.TryAppendTurn(newTurn)) throw new("invalid turn appended to game (this shouldve been validated beforehand).");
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
                            await SendAndAwaitGameAction(
                            new EGameAction.DoTurn
                            {
                                NewTurn = await _data.Game.MakePassiveTurn(),
                                Passed = true,
                                TurnCode = turnCode,
                            });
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

    private void DoForfeit(EPlayerSide forfeitingSide) =>
        SendClientboundMessage(
        _ =>
            new GameEndMessage
            {
                Result =
                    new EGameResult.Forfeit
                    {
                        TurnHistory = _data.Game.TurnHistoryArray(),
                        Forfeiter = forfeitingSide,
                    },
            });

    private void DoDraw() =>
        SendClientboundMessage(
        _ =>
            new GameEndMessage
            {
                Result =
                    new EGameResult.AgreedDraw
                    {
                        TurnHistory = _data.Game.TurnHistoryArray(),
                    },
            });

    private void DoUndo()
    {
        if (_data.Game.TryUndoTurn().CheckNone(out var undoneTurn)) throw new("invalid turn undo; should have been validated beforehand");
        SendClientboundMessage(
        _ =>
            new TurnUndoneMessage
            {
                UndoneTurnCode = undoneTurn.TurnCode,
            });
        _ = _data.Timers.CancelTimer(UNDO_TIMER_ID);
    }

    private void DoGameCompletion(GameEndSnapshot endingSnapshot)
    {
        SendClientboundMessage(
        _ =>
            new TurnEndMessage
            {
                TurnCode = _data.Game.CurrentPlay.TurnCode,
                Selections = endingSnapshot.Selections,
            });
        SendClientboundMessage(
        _ =>
            new GameEndMessage
            {
                Result =
                    new EGameResult.Completed
                    {
                        TurnHistory = _data.Game.TurnHistoryArray(),
                        Completion = endingSnapshot.Result,
                    },
            });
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