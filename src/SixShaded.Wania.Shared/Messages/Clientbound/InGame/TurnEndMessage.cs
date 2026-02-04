namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record TurnEndMessage : IInGameMessage
{
    public required TurnCode TurnCode { get; init; }
    public required TurnSelections Selections { get; init; }
}