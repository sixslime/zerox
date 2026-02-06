namespace SixShaded.Wania.Shared.GameConfig;

public class PassiveEntry
{
    internal PassiveEntry()
    { }

    public required string Alias { get; init; }
    public required InfiniteAPI.PlayerModifier Value { get; init; }
}