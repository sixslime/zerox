namespace SixShaded.Wania.Shared.MessageData.InGame;

public readonly struct TurnCode() : IEquatable<TurnCode>
{
    private readonly Guid _id = Guid.NewGuid();
    public required EPlayerSide PlayingSide { get; init; }
    public required int TurnIndex { get; init; }
    public required StateFZOUniversalHash StateHash { get; init; }
    public bool Equals(TurnCode other) => _id.Equals(other._id) && PlayingSide == other.PlayingSide && TurnIndex == other.TurnIndex && StateHash.Equals(other.StateHash);
    public override bool Equals(object? obj) => obj is TurnCode other && Equals(other);
    public override int GetHashCode() => _id.GetHashCode();
}