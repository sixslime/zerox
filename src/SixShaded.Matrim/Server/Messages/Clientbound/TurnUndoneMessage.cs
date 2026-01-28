namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record TurnUndoneMessage : IClientboundMessage
{
    public required TurnCode UndoneTurnCode { get; init; }
}