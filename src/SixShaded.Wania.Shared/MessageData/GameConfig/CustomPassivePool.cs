namespace SixShaded.Wania.Shared.MessageData.GameConfig;

public sealed record CustomPassivePool
{
    public required IReadOnlyList<InfiniteAPI.PlayerModifier> Passives { get; init; }
}