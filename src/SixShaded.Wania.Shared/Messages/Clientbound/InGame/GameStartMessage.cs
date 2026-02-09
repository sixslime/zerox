namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using MessageData;

public sealed record GameStartMessage : IClientboundMessage
{
    public required IStateFZO InitialState { get; init; }
}