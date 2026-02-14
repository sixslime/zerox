namespace SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record ConfirmedBans
{
    public KeyValuePair<EPlayerSide, int[]> PassiveBans { get; init; }
    public KeyValuePair<EPlayerSide, int[]> AbilityBans { get; init; }
}