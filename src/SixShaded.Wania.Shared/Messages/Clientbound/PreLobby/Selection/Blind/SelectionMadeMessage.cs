namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection.Blind;

using SixShaded.Wania.Shared.MessageData;
using SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record SelectionMadeMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required ESelectionPhase SelectionPhase { get; init; }
}