namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection;

using MessageData.PreLobby;

public sealed record RandomizedSelectionMadeMessage : IClientboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int Count { get; init; }
}