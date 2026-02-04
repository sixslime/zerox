namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record DenyUndoMessage : IInGameMessage
{
    public required TurnCode TurnCode { get; init; }
}