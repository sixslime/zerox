namespace SixShaded.Wania.Shared.Messages.Clientbound.Pregame;

public sealed record ReadyConfirmationCheckMessage : IClientboundMessage
{
    public required Guid ConfirmId { get; init; }
}