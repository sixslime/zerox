namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record DenyDrawMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
}