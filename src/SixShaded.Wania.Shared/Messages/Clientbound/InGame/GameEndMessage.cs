namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record GameEndMessage : IClientboundMessage
{
    public required EGameResult Result { get; init; }
}