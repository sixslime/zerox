namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame;

using SixShaded.Wania.Shared.MessageData;

public sealed record PregameAbortedMessage : IClientboundMessage
{
    public required EPlayerSide AbortingPlayer { get; init; }
}