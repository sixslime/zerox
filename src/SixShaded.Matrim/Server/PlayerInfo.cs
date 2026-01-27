namespace SixShaded.Matrim.Server;

public record PlayerInfo
{
    public required UserInfo User { get; init; }
    public required IClient Client { get; init; }
    public required int[] AbilitySelections { get; init; }
    public required int[] PassiveSelections { get; init; }
}