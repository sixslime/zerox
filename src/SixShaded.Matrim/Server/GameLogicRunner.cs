namespace SixShaded.Matrim.Server;

internal class GameLogicRunner
{
    public enum EDoTurnResult
    {
        Continue,
        GameEnd,
        Invalid,
    }
    public IStateFZO InitialState { get; }
    public IProcessorFZO Processor { get; }
    public IPStack<TurnSnapshot> TurnHistory { get; private set; }
    public IPSequence<TurnSnapshot> UndoneTurns { get; private set; }
    public TurnSnapshot CurrentTurn => TurnHistory.TopValue.Unwrap();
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

    // assumes DoStandardTurn korssa will always be pushed eventually.
    public async Task<bool> TryDoTurn(EPlayerSide side, int[][] selections, bool onlyValidate = false)
    {
        var inputter = new Inputter(selections);
        try
        {
            do
            {

            }
        }
        catch (InvalidSelectionException)
        {
            return false;
        }
    }

    private async Task RunToFirstTurn()
    {
        var blankInput = new Inputter([]);
        var state = InitialState;
        try
        {
            while (state.MemoryStack().GetAt(0).Unwrap().)
        }
    }

    public bool UndoTurn()
    {
        if (TurnHistory.Count <= 1) return false;
    }

    private class Inputter(int[][] selections) : IInputFZO
    {
        private readonly int[][] _selections = selections;
        private int _index = 0;

        public Task<int[]> GetSelection(Rog[] pool, int minCount, int maxCount)
        {
            if (_index >= _selections.Length) throw new InvalidSelectionException("No selections left");
            return _selections[_index++].ToCompletedTask();
        }
    }
}