namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using u.Constructs.Ability;
using u.Identifier;

public abstract record UnsourcedAbility : IAbility
{
    public required RecursiveMetaDefinition<Rog> Action { get; init; }
    public RecursiveMetaDefinition<Rog>? EnvironmentPremod { get; init; }
}