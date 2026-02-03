namespace SixShaded.Wania.Shared;

public record PlayerInfo
{
    public required int[] AbilitySelections { get; init; }
    public required int[] PassiveSelections { get; init; }
}