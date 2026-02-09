namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection.Draft;

using SixShaded.Wania.Shared.MessageData;
using SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record BatchTurnEndedMessage : IClientboundMessage
{
    public required EPlayerSide SelectingPlayer { get; init; }
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int[] Selections { get; init; }
    public required int BatchIndex { get; init; }
}