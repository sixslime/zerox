namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection;

using MessageData.PreLobby;

public sealed record SelectionPhaseStartedMessage : IClientboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
}