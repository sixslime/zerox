namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record UnknownMessageMessage : IClientboundMessage
{
    public required IServerboundMessage UnknownMessage { get; init; }
}