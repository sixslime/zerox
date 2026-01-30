namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record GameEndMessage : IClientboundMessage
{
    public required EGameResult Result { get; init; }
}