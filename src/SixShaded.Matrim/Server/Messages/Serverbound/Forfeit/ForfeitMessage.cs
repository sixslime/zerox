namespace SixShaded.Matrim.Server.Messages.Serverbound.Forfeit;

public sealed record ForfeitMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required bool Force { get; init; }
}