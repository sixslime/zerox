namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using Data;

public sealed record GameStartMessage : IClientboundMessage
{
    public required EPlayerSide ClientRepresents { get; init; }
    public required IStateFZO InitialState { get; init; }
}