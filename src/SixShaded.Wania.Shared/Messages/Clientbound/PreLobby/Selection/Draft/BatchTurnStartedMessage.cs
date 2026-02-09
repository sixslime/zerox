namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection.Draft;

using SixShaded.Wania.Shared.MessageData;
using SixShaded.Wania.Shared.MessageData.PreLobby;

public sealed record BatchTurnStartedMessage : IClientboundMessage
{
    public required EPlayerSide ForPlayer { get; init; }
    public required ESelectionPhase SelectionPhase { get; init; }
    public required int BatchSize { get; init; }
    public required int BatchIndex { get; init; }
}