namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection.Blind;

using SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record BlindSelectionRequiredMessage : IClientboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int Count { get; init; }
}