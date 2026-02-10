namespace SixShaded.Wania.Shared.Messages.Serverbound.PreLobby.Selection;

using MessageData.PreLobby;
public sealed record DraftBatchSelectionMessage : IServerboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int BatchIndex { get; init; }
    public required int[] Selections { get; init; }
}