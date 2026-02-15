namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using MessageData;
using MessageData.PreLobby;

public sealed record BansAnnouncementMessage : IClientboundMessage
{
    public required KeyValuePair<EPlayerSide, int[]>[] AbilityBans { get; init; }
    public required KeyValuePair<EPlayerSide, int[]>[] PassiveBans { get; init; }
}