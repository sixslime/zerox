namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame.Selection;

using SixShaded.Wania.Shared.MessageData;
using SixShaded.Wania.Shared.MessageData.Pregame;

public sealed record SelectionMadeMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required ESelectionPhase SelectionPhase { get; init; }
}