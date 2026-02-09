namespace SixShaded.Wania.Shared.Data.GameConfig;

public sealed record CustomWaniaModifier
{
    public required InfiniteAPI.GameModifier Modifier { get; init; }
}