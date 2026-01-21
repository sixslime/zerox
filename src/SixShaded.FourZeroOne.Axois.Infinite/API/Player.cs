namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public record Player
{
    public required string Id { get; init; }
    public required int HandSize { get; init; }
    public required IEnumerable<IAbility> Deck { get; init; }
    public required IEnumerable<RecursiveMetaDefinition<IRoveggi<u.Identifier.uPlayerIdentifier>, Rog>> Modifiers { get; init; }
    public required int PerspectiveRotation { get; init; }

}