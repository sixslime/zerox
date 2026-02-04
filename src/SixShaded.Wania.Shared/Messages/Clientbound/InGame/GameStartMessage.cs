namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record GameStartMessage : IInGameMessage
{
    public required EPlayerSide ClientRepresents { get; init; }
    public required IStateFZO InitialState { get; init; }
}