namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection.Draft;

using SixShaded.Wania.Shared.MessageData;
using SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record BatchRequiredMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int BatchSize { get; init; }
    public required int BatchIndex { get; init; }
}