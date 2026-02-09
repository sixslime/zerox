namespace MessageData.GameConfig;

public sealed record CustomPassivePool
{
    public required IReadOnlyList<InfiniteAPI.PlayerModifier> Passives { get; init; }
}