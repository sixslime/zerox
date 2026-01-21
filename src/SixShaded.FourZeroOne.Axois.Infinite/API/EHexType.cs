namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public abstract record EHexType
{
    public string? UnitSpawn { get; init; }

    internal record Open : EHexType
    { }

    internal record Wall : EHexType
    { }

    internal record Control : EHexType
    { }

    internal record Base : EHexType
    {
        public required string OwnerId { get; init; }
    }
}