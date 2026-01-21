namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public abstract record EHexType
{
    public record Open : EHexType
    { }
    public record Wall : EHexType { }

    public record Control : EHexType
    { }

    public record Base : EHexType
    {
        public required string Owner { get; init; }
    }
}