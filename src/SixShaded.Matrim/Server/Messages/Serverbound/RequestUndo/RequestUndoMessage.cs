namespace SixShaded.Matrim.Server.Messages.Serverbound.RequestUndo;

public sealed record RequestUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}