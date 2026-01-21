namespace SixShaded.FourZeroOne.Axois.Infinite.API;

internal class Arena
{
    public required string Layout { get; init; }
    public required Dictionary<char, HexType> Key { get; init; }
}