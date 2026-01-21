namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using u.Constructs.Ability;
using u.Identifier;
public abstract record UnsourcedAbility : IAbility
{
    public required MetaDefinition<Rog> Action { get; init; }
}