namespace SixShaded.Matrim.Server;

internal record TurnSnapshot
{
    public required TurnCode TurnCode { get; init; }

    /// <summary>
    /// Stops the state where the top memory's uGame.CURRENT_PLAYER is no longer this player.
    /// </summary>
    public required IStateFZO State { get; init; }
    public required TurnSelections PreviousSelections { get; init; }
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