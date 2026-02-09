namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using MessageData;

public sealed record TurnUndoneMessage : IClientboundMessage
{
    public required TurnCode UndoneTurnCode { get; init; }
}