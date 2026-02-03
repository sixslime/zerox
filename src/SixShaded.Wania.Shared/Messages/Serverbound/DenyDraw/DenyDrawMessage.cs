namespace SixShaded.Wania.Shared.Messages.Serverbound.DenyDraw;

public sealed record DenyDrawMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}