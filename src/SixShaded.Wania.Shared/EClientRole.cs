namespace SixShaded.Wania.Shared;

public abstract record EClientRole
{
    public sealed record Player : EClientRole
    {
        public required EPlayerSide Side { get; init; }
    }
    public sealed record Spectator : EClientRole;
}