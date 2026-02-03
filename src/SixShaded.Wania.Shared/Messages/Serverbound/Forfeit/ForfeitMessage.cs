namespace SixShaded.Wania.Shared.Messages.Serverbound.Forfeit;

public sealed record ForfeitMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required bool Force { get; init; }
}