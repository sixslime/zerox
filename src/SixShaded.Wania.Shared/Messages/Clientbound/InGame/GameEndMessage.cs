namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using Data;

public sealed record GameEndMessage : IClientboundMessage
{
    public required EGameResult Result { get; init; }
}