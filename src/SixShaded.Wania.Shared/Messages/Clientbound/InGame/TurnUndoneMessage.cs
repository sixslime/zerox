namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record TurnUndoneMessage : IInGameMessage
{
    public required TurnCode UndoneTurnCode { get; init; }
}