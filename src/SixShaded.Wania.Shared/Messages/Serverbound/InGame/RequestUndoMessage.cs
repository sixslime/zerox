namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record RequestUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}