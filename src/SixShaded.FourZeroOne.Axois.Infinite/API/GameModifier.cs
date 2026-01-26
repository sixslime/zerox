namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public record GameModifier
{
    public required RecursiveMetaDefinition<Rog> Definition { get; init; }
}