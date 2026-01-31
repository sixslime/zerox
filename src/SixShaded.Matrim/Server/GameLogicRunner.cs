namespace SixShaded.Matrim.Server;

using FourZeroOne.Axois.Infinite.Rovetus;
using FourZeroOne.Axois.Infinite.Rovetus.Constructs;
using FourZeroOne.Axois.Infinite.Rovetus.Data;
using FourZeroOne.Axois.Infinite.Rovetus.Identifier;
using FourZeroOne.Axois.Infinite.Rovetus.Anchors;
using FourZeroOne.Roveggi.Defined;
using Internal;

internal class GameLogicRunner
{
    private abstract class Inputter : IInputFZO
    {
        private readonly List<int[]> _inputList = new();
        public TurnSelections Selections => _inputList.ToArray();
        protected abstract Task<int[]> SelectionImplementation(Rog[] pool, int minCount, int maxCount);

        public async Task<int[]> GetSelection(Rog[] pool, int minCount, int maxCount)
        {
            int[] o = await SelectionImplementation(pool, minCount, maxCount);
            _inputList.Add(o);
            return o;
        }
    }

    private class PassiveInputter : Inputter
    {
        protected override Task<int[]> SelectionImplementation(Rog[] pool, int minCount, int maxCount)
        {
            if (minCount == 1)
            {
                for (int i = 0; i < pool.Length; i++)
                {
                    if (pool[i] is IRoveggi<uCancelMarker>)
                    {
                        return
                            new[]
                            {
                                i,
                            }.ToCompletedTask();
                    }
                }
            }
            Logger.Warn($"Passive inputter could not select a cancel marker; selecting first {minCount} element(s).");
            return Iter.Range(0, minCount).ToArray().ToCompletedTask();
        }
    }

    private class FixedInputter(TurnSelections selections) : Inputter
    {
        private readonly TurnSelections _selections = selections;
        private int _index;

        protected override Task<int[]> SelectionImplementation(Rog[] pool, int minCount, int maxCount)
        {
            return _index < _selections.Count
                ? _selections[_index++].ToCompletedTask()
                : throw new InvalidSelectionException("No selections left");
        }
    }

    public GameLogicRunner(GameStartArgs args)
    {
        InitialState =
            args.FZOImplementation.State.Initialize(
            new InfiniteAPI.GameConfig
            {
                Arena = StandardRegistry.ARENAS[args.ArenaSelection].Value,
                Modifiers = args.GameModifierSelections.Map(i => StandardRegistry.GAME_MODIFIERS[i].Value),
                Players =
                [
                    new()
                    {
                        Id = "blue",
                        Deck = args.BluePlayer.AbilitySelections.Map(i => StandardRegistry.ABILITIES[i].Value),
                        HandSize = 4,
                        Modifiers = args.BluePlayer.PassiveSelections.Map(i => StandardRegistry.PASSIVES[i].Value),
                        PerspectiveRotation = 0,
                    },
                    new()
                    {
                        Id = "red",
                        Deck = args.RedPlayer.AbilitySelections.Map(i => StandardRegistry.ABILITIES[i].Value),
                        HandSize = 4,
                        Modifiers = args.RedPlayer.PassiveSelections.Map(i => StandardRegistry.PASSIVES[i].Value),
                        PerspectiveRotation = 3,
                    },
                ],
            }.ToStateOrigin(args.FZOImplementation.EmptyMemory));
        TurnHistory = new PStack<TurnSnapshot>();
        UndoneTurns = new PSequence<TurnSnapshot>();
        Processor = args.FZOImplementation.Processor;
    }

    public IStateFZO InitialState { get; }
    public IProcessorFZO Processor { get; }
    public IPStack<TurnSnapshot> TurnHistory { get; private set; }
    public IPSequence<TurnSnapshot> UndoneTurns { get; private set; }
    public TurnSnapshot CurrentPlay => TurnHistory.TopValue.Expect(() => new("GameLogicRunner uninitialized"));

    public TurnSnapshot[] TurnHistoryArray()
    {
        int count = TurnHistory.Count;
        var o = new TurnSnapshot[count];
        foreach (var (i, turn) in TurnHistory.Elements.Enumerate())
        {
            o[count - i - 1] = turn;
        }
        return o;
    }
    public async Task<bool> Initialize()
    {
        if (TurnHistory.Count != 0) return false;
        await SetupFirstTurn();
        return true;
    }

    public Task<IOption<IResult<TurnSnapshot, GameEndSnapshot>>> TryMakeTurn(TurnSelections selections) => DoTurnWithInputter(new FixedInputter(selections));

    public bool TryAppendTurn(TurnSnapshot newTurn)
    {
        if (newTurn.TurnCode.TurnIndex != CurrentPlay.TurnCode.TurnIndex + 1) return false;
        TurnHistory = TurnHistory.WithEntries(newTurn);
        return true;
    }

    public async Task<IResult<TurnSnapshot, GameEndSnapshot>> MakePassiveTurn() => (await DoTurnWithInputter(new PassiveInputter())).Expect(() => new("Passive inputter should never make invalid selections"));

    public IOption<TurnSnapshot> TryUndoTurn(bool noAction = false)
    {
        if (TurnHistory.TopValue.CheckNone(out var turn) || TurnHistory.Count <= 1) return new None<TurnSnapshot>();
        if (noAction) return turn.AsSome();
        UndoneTurns = UndoneTurns.WithEntries(turn);
        TurnHistory = TurnHistory.At(1).Unwrap();
        return turn.AsSome();
    }

    private async Task<IOption<IResult<TurnSnapshot, GameEndSnapshot>>> DoTurnWithInputter(Inputter inputter)
    {
        if (TurnHistory.TopValue.CheckNone(out var currentTurn)) throw new("GameLogicRunner uninitialized.");
        var state = currentTurn.State;
        var playingSide = currentTurn.TurnCode.PlayingSide;
        try
        {
            while (GetPlayingSide(state) == playingSide)
            {
                if ((await ProcessorStep(state, inputter)).Invert().Split(out var completed, out state!))
                {
                    return new GameEndSnapshot
                        {
                            Result = completed,
                            Selections = inputter.Selections,
                        }.AsErr(Hint<TurnSnapshot>.HINT)
                        .AsSome();
                }
            }
        }
        catch (InvalidSelectionException) { return new None<IResult<TurnSnapshot, GameEndSnapshot>>(); }
        return MakeTurnSnapshot(state, inputter.Selections).AsOk(Hint<GameEndSnapshot>.HINT).AsSome();
    }

    private async Task SetupFirstTurn()
    {
        var inputter = new FixedInputter(new([]));
        var state = InitialState;
        try
        {
            while (state.CurrentMemory()
            .Unwrap()
            .Memory
            .GetObject(new Roveggi<uGameAnchor>().Rovedanggi())
            .RemapAs(
            game =>
                game.GetComponent(uGame.CURRENT_PLAYER))
            .Press()
            .IsSome()
            .Not())
            {
                var storedState = state;
                if ((await ProcessorStep(state, inputter)).Invert().Split(out _, out state!)) throw new GameLogicException(storedState, "Game ended without any turns.");
            }
        }
        catch (InvalidSelectionException) { throw new UndelegatedSelectionPromptException(state); }
        TurnHistory = TurnHistory.WithEntries(MakeTurnSnapshot(state, new([])));
    }

    // Returns none and sets GameCompletion if processor returns EProcessorHalt.Completed (unless onlyValidate is true).
    private async Task<IResult<IStateFZO, EProcessorHalt.Completed>> ProcessorStep(IStateFZO state, Inputter inputter) =>
        (await Processor.GetNextStep(state, inputter)).Split(out var step, out var halt)
            ? state.WithStep(step).AsOk(Hint<EProcessorHalt.Completed>.HINT)
            : (halt is EProcessorHalt.Completed complete
                ? complete
                : throw new GameLogicException(state, "Unexpected processor halt: " + halt)).AsErr(Hint<IStateFZO>.HINT);

    private static EPlayerSide GetPlayingSide(IStateFZO state) =>
        (EPlayerSide)
        state.CurrentMemory()
            .Unwrap()
            .Memory
            .GetObject(new Roveggi<uGameAnchor>().Rovedanggi())
            .Expect(() => new GameLogicException(state, "No game data in game anchor."))
            .GetComponent(uGame.CURRENT_PLAYER)
            .Expect(() => new GameLogicException(state, "uGame.CURRENT_PLAYER is unset."))
            .GetComponent(uPlayerIdentifier.NUMBER)
            .Expect(() => new GameLogicException(state, "uGame.CURRENT_PLAYER does not have uPlayerIdentifier.NUMBER."))
            .Value;

    private TurnSnapshot MakeTurnSnapshot(IStateFZO state, TurnSelections selections, int? indexOverride = null) =>
        new()
        {
            PreviousSelections = selections,
            State = state,
            TurnCode =
                new()
                {
                    TurnIndex = indexOverride ?? TurnHistory.Count,
                    PlayingSide = GetPlayingSide(state),
                    StateHash = state.GetUniversalHash(),
                },
        };
}