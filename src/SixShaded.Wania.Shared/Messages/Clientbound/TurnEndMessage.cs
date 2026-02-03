namespace SixShaded.Wania.Shared.Messages.Clientbound;

public sealed record TurnEndMessage : IClientboundMessage
{
    public required TurnCode TurnCode { get; init; }
    public required TurnSelections Selections { get; init; }
}