namespace SixShaded.Matrim.Server;

public class UserInfo
{
    public Guid UUID { get; } = Guid.NewGuid();
    public override bool Equals(object? obj) => obj is UserInfo other && other.UUID == UUID;
    public override int GetHashCode() => UUID.GetHashCode();
}