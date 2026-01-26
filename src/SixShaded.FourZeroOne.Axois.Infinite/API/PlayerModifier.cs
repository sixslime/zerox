namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public record PlayerModifier
{
    public required RecursiveMetaDefinition<IRoveggi<u.Identifier.uPlayerIdentifier>, Rog> Definition { get; init; }
}