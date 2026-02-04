namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record DenyUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}