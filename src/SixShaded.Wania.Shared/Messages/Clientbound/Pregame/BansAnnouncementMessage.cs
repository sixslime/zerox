namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame;

using SixShaded.Wania.Shared.MessageData;

public sealed record BansAnnouncementMessage : IClientboundMessage
{
    public required KeyValuePair<EPlayerSide, int[]>[] AbilityBans { get; init; }
    public required KeyValuePair<EPlayerSide, int[]>[] PassiveBans { get; init; }
}