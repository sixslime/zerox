namespace SixShaded.Matrim.Server.Messages.Serverbound.SyncData.Responses;

public sealed record Ok : ISyncDataResponse
{
    public required TurnSnapshot[] TurnHistory { get; init; }
    public required TurnSnapshot[] UndoneTurns { get; init; }

    /// <summary>
    ///     First Option is whether requests are available this turn, second is whether there exists a currently pending one.
    /// </summary>
    public required IOption<IOption<WithTimeout<EPlayerSide[]>>> DrawRequests { get; init; }

    /// <summary>
    ///     First Option is whether requests are available this turn, second is whether there exists a currently pending one.
    /// </summary>
    public required IOption<IOption<WithTimeout<EPlayerSide[]>>> UndoRequests { get; init; }
}