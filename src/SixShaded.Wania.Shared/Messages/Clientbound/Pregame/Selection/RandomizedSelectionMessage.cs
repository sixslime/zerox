namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame.Selection;

using SixShaded.Wania.Shared.MessageData.Pregame;

public sealed record RandomizedSelectionMadeMessage : IClientboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int Count { get; init; }
}