namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

using MessageData;

public sealed record DenyUndoMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}