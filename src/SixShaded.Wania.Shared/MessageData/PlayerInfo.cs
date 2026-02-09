namespace SixShaded.Wania.Shared.MessageData;

public record PlayerInfo
{
    public required InfiniteAPI.IAbility[] AbilitySelections { get; init; }
    public required InfiniteAPI.PlayerModifier[] PassiveSelections { get; init; }
}