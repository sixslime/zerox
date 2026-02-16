namespace SixShaded.Wania.Shared.MessageData;

public abstract record EClientRole
{
    public sealed record Player : EClientRole
    {
        public required EPlayerSide Side { get; init; }
    }

    public sealed record Spectator : EClientRole
    {
        public required IOption<int> PositionInQueue { get; init; }
    }
}