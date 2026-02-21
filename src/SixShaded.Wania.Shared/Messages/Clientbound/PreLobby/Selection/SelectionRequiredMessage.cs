namespace SixShaded.Wania.Shared.Messages.Clientbound.PreLobby.Selection;

using SixShaded.Wania.Shared.MessageData.PreLobby;
using SixShaded.Wania.Shared.MessageData;

public sealed record SelectionRequiredMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required ERequiredSelection RequiredSelection { get; init; }
}