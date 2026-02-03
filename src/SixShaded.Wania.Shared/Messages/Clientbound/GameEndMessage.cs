namespace SixShaded.Wania.Shared.Messages.Clientbound;

public sealed record GameEndMessage : IClientboundMessage
{
    public required EGameResult Result { get; init; }
}