namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame;

using SixShaded.Wania.Shared.MessageData;

public sealed record PicksAnnouncementMessage : IClientboundMessage
{
    public required KeyValuePair<EPlayerSide, int[]>[] AbilityPicks { get; init; }
    public required KeyValuePair<EPlayerSide, int[]>[] PassivePicks { get; init; }
}