namespace SixShaded.Wania.Shared.Messages.Clientbound.RoleAssignment;

public sealed record RoleUpdatedMessage : IClientboundMessage
{
    public required MessageData.EClientRole ClientRole { get; init; }
}