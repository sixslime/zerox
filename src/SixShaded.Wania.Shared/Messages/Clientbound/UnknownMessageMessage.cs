namespace SixShaded.Wania.Shared.Messages.Clientbound;

public sealed record UnknownMessageMessage : IClientboundMessage
{
    public required IServerboundMessage UnknownMessage { get; init; }
}