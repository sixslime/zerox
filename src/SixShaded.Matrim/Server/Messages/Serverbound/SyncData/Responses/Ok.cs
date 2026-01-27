namespace SixShaded.Matrim.Server.Messages.Serverbound.SyncData.Responses;

public sealed record Ok : ISyncDataResponse
{
    public required TurnCode TurnCode { get; init; }
    public required IStateFZO GameState { get; init; }
}