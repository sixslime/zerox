namespace SixShaded.Matrim.Server.Messages.Serverbound.SyncData.Responses;

public sealed record Ok : ISyncDataResponse
{
    public required TurnCode TurnCode { get; init; }
    public required StateFZOUniversalHash StateHash { get; init; }
    public required IStateFZO StateData { get; init; }
    public required IReadOnlyList<IStateFZO> StateHistory { get; init; }
    public required IOption<Clientbound.DrawRequestedMessage> DrawRequest { get; init; }
    public required IOption<WithTimeout<EPlayerSide>> UndoRequest { get; init; }
}