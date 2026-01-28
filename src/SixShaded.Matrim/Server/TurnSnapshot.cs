namespace SixShaded.Matrim.Server;

internal record TurnSnapshot
{
    public required int TurnIndex { get; init; }
    public required TurnCode TurnCode { get; init; }

    /// <summary>
    /// Stops the state where the top memory's uGame.CURRENT_PLAYER is no longer this player.
    /// </summary>
    public required IStateFZO State { get; init; }
    public IOption<EProcessorHalt.Completed> GameEnd { get; init; } = new None<EProcessorHalt.Completed>();

    private readonly int[][] _previousSelections = null!;

    public required int[][] PreviousSelections
    {
        get
        {
            int[][] o = new int[_previousSelections.Length][];
            for (int i = 0; i < _previousSelections.Length; i++)
            {
                o[i] = new int[_previousSelections[i].Length];
                Array.Copy(_previousSelections[i], o[i], _previousSelections[i].Length);
            }
            return o;
        }
        init => _previousSelections = value;
    }

    private StateFZOUniversalHash? _cachedHash;
    public StateFZOUniversalHash StateHash
    {
        get
        {
            var o = _cachedHash ?? State.GetUniversalHash();
            _cachedHash = o;
            return o;
        }
    }
}