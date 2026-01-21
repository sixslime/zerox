namespace SixShaded.FourZeroOne.Axois.Infinite.Rovetus.Config;

using Identifier;

public interface uMapDeclaration : IConcreteRovetu
{
    public static readonly Varovu<uMapDeclaration, IRoveggi<uHexIdentifier>, IRoveggi<Constructs.HexTypes.uHexType>> HEXES = new("hexes");
    public static readonly Varovu<uMapDeclaration, IRoveggi<uHexIdentifier>, IRoveggi<uPlayerIdentifier>> UNIT_SPAWNS = new("unit_spawns");
}