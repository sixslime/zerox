namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using Data;

public sealed record TurnUndoneMessage : IClientboundMessage
{
    public required TurnCode UndoneTurnCode { get; init; }
}