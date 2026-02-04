namespace SixShaded.Wania.Shared.Messages.Serverbound.InGame;

public sealed record DoTurnMessage : IServerboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required TurnSelections Selections { get; init; }
}