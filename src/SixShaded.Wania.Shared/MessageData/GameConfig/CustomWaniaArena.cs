namespace SixShaded.Wania.Shared.MessageData.GameConfig;

public sealed record CustomWaniaArena
{
    public required InfiniteAPI.Arena Arena { get; init; }
}