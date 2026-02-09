namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using MessageData;
using MessageData.InGame;

public sealed record UndoRequestedMessage : IClientboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required EPlayerSide InitiatingSide { get; init; }
    public required IOption<DateTime> Timeout { get; init; }
}