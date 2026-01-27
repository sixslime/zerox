namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record DrawRequestedMessage : IClientboundMessage
{
    public required EPlayerSide InitiatingSide { get; init; }
    public required DateTime Timeout { get; init; }
}