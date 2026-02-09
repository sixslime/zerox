namespace SixShaded.Wania.Shared.Messages.Clientbound.InGame;

using MessageData;
using MessageData.InGame;

public sealed record TurnUndoneMessage : IClientboundMessage
{
    public required TurnCode UndoneTurnCode { get; init; }
}