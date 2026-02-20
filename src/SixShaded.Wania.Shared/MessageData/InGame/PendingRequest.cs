namespace SixShaded.Wania.Shared.MessageData.InGame;

public record PendingRequest
{
    public required EPlayerSide Initiator { get; init; }
    public required IOption<DateTime> Timeout { get; init; }
}