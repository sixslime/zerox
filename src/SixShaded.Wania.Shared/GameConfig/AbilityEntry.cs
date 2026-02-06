namespace SixShaded.Wania.Shared.GameConfig;

public record AbilityEntry
{
    internal AbilityEntry()
    { }

    public required string Alias { get; init; }
    public required InfiniteAPI.IAbility Value { get; init; }
}