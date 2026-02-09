namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection;

using MessageData.PreLobby;

public sealed record SelectionPhaseEndedMessage : IClientboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
}