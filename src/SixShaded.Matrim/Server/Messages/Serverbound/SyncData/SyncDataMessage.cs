namespace SixShaded.Matrim.Server.Messages.Serverbound.SyncData;

public sealed record SyncDataMessage : IServerboundMessage
{
    public required ERequestedData RequestedData { get; init; }
    public enum ERequestedData
    {
        TurnCodeOnly,
        StateHash,
        StateData,
        StateHistory,
    }
}