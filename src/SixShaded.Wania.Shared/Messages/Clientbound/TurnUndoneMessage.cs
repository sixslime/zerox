namespace SixShaded.Wania.Shared.Messages.Clientbound;

public sealed record TurnUndoneMessage : IClientboundMessage
{
    public required TurnCode UndoneTurnCode { get; init; }
}