namespace SixShaded.Matrim.Server.Messages.Serverbound.DenyDraw;

public sealed record DenyDrawMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}