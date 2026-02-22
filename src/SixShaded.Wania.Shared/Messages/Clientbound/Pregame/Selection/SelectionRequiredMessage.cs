namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame.Selection;

using SixShaded.Wania.Shared.MessageData;
using SixShaded.Wania.Shared.MessageData.Pregame;

public sealed record SelectionRequiredMessage : IClientboundMessage
{
    public required EPlayerSide Player { get; init; }
    public required ERequiredSelection RequiredSelection { get; init; }
}