namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection;

using SixShaded.Wania.Shared.MessageData.PreLobby;
using SixShaded.Wania.Shared.MessageData;

public sealed record SelectionMadeMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required ESelectionPhase SelectionPhase { get; init; }
}