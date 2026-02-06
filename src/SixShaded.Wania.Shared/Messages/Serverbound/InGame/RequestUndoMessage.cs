namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

using Data;

public sealed record RequestUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}