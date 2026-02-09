namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection.Draft;

using SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record DraftSelectionEndedMessage : IClientboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
}