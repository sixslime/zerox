namespace SixShaded.Wania.Server.Internal.Logical;

internal record PlayerClientInfo
{
    public required PlayerInfo Player { get; init; }
    public required IClient Client { get; init; }
}
