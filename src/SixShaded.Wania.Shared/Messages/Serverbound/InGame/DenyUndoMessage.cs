namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

using Data;

public sealed record DenyUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}