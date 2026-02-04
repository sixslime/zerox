namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record RequestUndoMessage : IInGameMessage
{
    public required TurnCode TurnCode { get; init; }
}