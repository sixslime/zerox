namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record RequestDrawMessage : IInGameMessage
{
    public required TurnCode TurnCode { get; init; }
}