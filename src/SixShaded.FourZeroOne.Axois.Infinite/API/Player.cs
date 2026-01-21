namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public record Player
{
    public required int HandSize { get; init; }
    public required IEnumerable<IAbility> Deck { get; init; }
    public required IEnumerable<MetaDefinition<IRoveggi<u.Identifier.uPlayerIdentifier>, Rog>> Modifiers { get; init; }
    public required int PerspectiveRotation { get; init; }

}