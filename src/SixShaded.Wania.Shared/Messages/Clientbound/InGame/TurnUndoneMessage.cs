namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

public sealed record TurnUndoneMessage : IClientboundMessage
{
    public required TurnCode UndoneTurnCode { get; init; }
}