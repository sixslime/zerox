namespace SixShaded.Matrim.Server.Messages.Serverbound.DenyUndo;

public sealed record DenyUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}