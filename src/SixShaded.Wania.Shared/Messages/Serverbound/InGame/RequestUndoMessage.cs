namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

using MessageData;

public sealed record RequestUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}