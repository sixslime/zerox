namespace MessageData.GameConfig;

public sealed record CustomAbilityPool
{
    public required IReadOnlyList<InfiniteAPI.IAbility> Abilities { get; init; }
}