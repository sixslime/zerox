namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record DenyDrawMessage : IInGameMessage
{
    public required TurnCode TurnCode { get; init; }
}