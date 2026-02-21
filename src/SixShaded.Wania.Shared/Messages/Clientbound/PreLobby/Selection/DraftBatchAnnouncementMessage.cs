namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection;

using SixShaded.Wania.Shared.MessageData.PreLobby;
using SixShaded.Wania.Shared.MessageData;

public sealed record DraftBatchAnnouncementMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required EMadeSelection.Draft MadeSelection { get; init; }
}