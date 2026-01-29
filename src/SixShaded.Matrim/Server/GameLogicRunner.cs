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
    public IStateFZO InitialState { get; }
    public IProcessorFZO Processor { get; }
    public IPStack<TurnSnapshot> TurnHistory { get; private set; }
    public IPSequence<TurnSnapshot> UndoneTurns { get; private set; }
    private IOption<EProcessorHalt.Completed> _gameCompletion;
    public IResult<TurnSnapshot, EProcessorHalt.Completed> CurrentPlay => _gameCompletion.OrElseErr(() => TurnHistory.TopValue.Expect(() => new("GameLogicRunner uninitialized"))).Invert();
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
        _gameCompletion = new None<EProcessorHalt.Completed>();
    }

    public async Task<bool> Initialize()
    {
        if (TurnHistory.Count != 0) return false;
        await RunToFirstTurn();
        return true;
    }

    public async Task<bool> TryDoTurn(TurnSelections selections, bool onlyValidate = false)
    {
        if (TurnHistory.TopValue.CheckNone(out var currentTurn)) throw new("GameLogicRunner uninitialized.");
        var inputter = new Inputter(selections);
        var state = currentTurn.State;
        var playingSide = currentTurn.TurnCode.PlayingSide;
        try
        {
            while (GetPlayingSide(state) == playingSide)
            {
                if ((await ProcessorStep(state, inputter, onlyValidate)).CheckNone(out state!)) break;
            }
        }
        catch (InvalidSelectionException)
        {
            return false;
        }
        if (!onlyValidate)
            TurnHistory = TurnHistory.WithEntries(MakeTurnSnapshot(state, selections));
        return true;
    }

    private async Task RunToFirstTurn()
    {
        var inputter = new Inputter([]);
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
                if ((await ProcessorStep(state, inputter, false)).CheckNone(out state!)) break;
            }
        }
        catch (InvalidSelectionException)
        {
            throw new UndelegatedSelectionPromptException(state);
        }
        TurnHistory = TurnHistory.WithEntries(MakeTurnSnapshot(state, []));
    }

    // Returns none and sets GameCompletion if processor returns EProcessorHalt.Completed (unless onlyValidate is true).
    private async Task<IOption<IStateFZO>> ProcessorStep(IStateFZO state, Inputter inputter, bool onlyValidate)
    {
        if ((await Processor.GetNextStep(state, inputter)).Split(out var step, out var halt))
        {
            return state.WithStep(step).AsSome();
        }
        else
        {
            var completion =
                halt switch
                {
                    EProcessorHalt.Completed complete => complete.AsSome(),
                    _ => throw new("Unexpected processor halt: " + halt)
                };
            if (!onlyValidate)
                _gameCompletion = completion;
            return new None<IStateFZO>();
        }
    }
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
                }
        };
    public bool UndoTurn()
    {
        if (TurnHistory.Count <= 1) return false;
    }

    private class Inputter(TurnSelections selections) : IInputFZO
    {
        private readonly TurnSelections _selections = selections;
        private int _index = 0;

        public Task<int[]> GetSelection(Rog[] pool, int minCount, int maxCount)
        {
            if (_index >= _selections.Count) throw new InvalidSelectionException("No selections left");
            return _selections[_index++].ToCompletedTask();
        }
    }
}