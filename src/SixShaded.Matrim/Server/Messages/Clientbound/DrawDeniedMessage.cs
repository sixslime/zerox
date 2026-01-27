namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record DrawDeniedMessage : IClientboundMessage
{
    public required EPlayerSide DenyingSide { get; init; }
}