namespace SixShaded.Wania.Shared.GameConfig;

public class AbilityEntry
{
    internal AbilityEntry()
    { }

    public required string Alias { get; init; }
    public required InfiniteAPI.IAbility Value { get; init; }
}