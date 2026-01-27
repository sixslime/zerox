namespace SixShaded.Matrim.Server.Messages.Serverbound.RequestDraw;

public sealed record RequestDrawMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}