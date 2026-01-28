namespace SixShaded.Matrim.Server;

internal record TurnSnapshot
{
    public required int TurnIndex { get; init; }
    public required TurnCode TurnCode { get; init; }
    public required IStateFZO State { get; init; }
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