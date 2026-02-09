namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using MessageData;
using MessageData.InGame;

public sealed record GameEndMessage : IClientboundMessage
{
    public required EGameResult Result { get; init; }
}