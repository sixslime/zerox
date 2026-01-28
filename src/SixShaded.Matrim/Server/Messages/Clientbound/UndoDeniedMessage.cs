namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record UndoDeniedMessage : IClientboundMessage
{
    public required EPlayerSide DenyingSide { get; init; }
}