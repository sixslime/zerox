namespace SixShaded.Wania.Shared.Messages.ServerResponses.RoleAssignment;

using Data;

public sealed record Assigned : IServerResponse
{
    public required EClientRole ClientRole { get; init; }
}