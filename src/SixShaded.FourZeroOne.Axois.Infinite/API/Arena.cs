namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public record Arena
{
    public required string Layout { get; init; }
    public required Dictionary<char, EHexType> Key { get; init; }
}