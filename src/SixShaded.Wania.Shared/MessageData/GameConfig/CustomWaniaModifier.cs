namespace SixShaded.Wania.Shared.MessageData.GameConfig;

public sealed record CustomWaniaModifier
{
    public required InfiniteAPI.GameModifier Modifier { get; init; }
}