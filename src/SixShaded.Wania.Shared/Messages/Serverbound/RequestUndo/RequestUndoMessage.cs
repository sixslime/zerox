namespace SixShaded.Wania.Shared.Messages.Serverbound.RequestUndo;

public sealed record RequestUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}