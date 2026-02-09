namespace SixShaded.Wania.Shared.Messages.Clientbound.RoleAssignment;

public sealed record RoleUpdatedMessage : IClientboundMessage
{
    public required Data.EClientRole ClientRole { get; init; }
}