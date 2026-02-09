namespace SixShaded.Wania.Shared.MessageData.InGame;

public abstract record EGameResult
{
    public sealed record Completed : EGameResult
    {
        public required EProcessorHalt.Completed Completion { get; init; }
    }

    public sealed record Forfeit : EGameResult
    {
        public required EPlayerSide Forfeiter { get; init; }
    }

    public sealed record AgreedDraw : EGameResult
    { }

    public required TurnSnapshot[] TurnHistory { get; init; }
}