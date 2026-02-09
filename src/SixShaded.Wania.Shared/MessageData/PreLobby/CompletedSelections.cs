namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record CompletedSelections
{
    public required int[] PassiveBans { get; init; }
    public required int[] AbilityBans { get; init; }
    public required int[] PassivePicks { get; init; }
    public required int[] AbilityPicks { get; init; }
}