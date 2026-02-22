namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame.Selection;

using SixShaded.Wania.Shared.MessageData;
using SixShaded.Wania.Shared.MessageData.Pregame;

public sealed record DraftBatchAnnouncementMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required EMadeSelection.Draft MadeSelection { get; init; }
}