namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby;

using MessageData;
using MessageData.PreLobby;

public sealed record PicksAnnouncementMessage : IClientboundMessage
{
    public required KeyValuePair<EPlayerSide, int[]>[] AbilityPicks { get; init; }
    public required KeyValuePair<EPlayerSide, int[]>[] PassivePicks { get; init; }
}