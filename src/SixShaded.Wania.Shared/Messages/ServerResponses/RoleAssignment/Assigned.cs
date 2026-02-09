namespace SixShaded.Wania.Shared.Messages.ServerResponses.RoleAssignment;

using MessageData;

public sealed record Assigned : IServerResponse
{
    public required EClientRole ClientRole { get; init; }
}