namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record GameEndMessage : IInGameMessage
{
    public required EGameResult Result { get; init; }
}