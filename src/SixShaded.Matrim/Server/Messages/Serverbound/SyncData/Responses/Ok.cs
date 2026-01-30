namespace SixShaded.Matrim.Server.Messages.Serverbound.SyncData.Responses;

public sealed record Ok : ISyncDataResponse
{
    public required TurnSnapshot[] TurnHistory { get; init; }
    public required IOption<WithTimeout<EPlayerSide[]>> DrawRequests { get; init; }
    public required IOption<WithTimeout<EPlayerSide[]>> UndoRequests { get; init; }
}