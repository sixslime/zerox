namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection.Draft;

using SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record DraftSelectionRequiredMessage : IClientboundMessage
{
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int Count { get; init; }
    public required int FirstBatchSize { get; init; }
    public required int BatchSize { get; init; }
    public required bool AllowCopying { get; init; }
}