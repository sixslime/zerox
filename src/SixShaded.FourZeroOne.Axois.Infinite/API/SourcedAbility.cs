namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using u.Constructs.Ability;
using u.Identifier;

public abstract record SourcedAbility : IAbility
{
    public required AbilityHitArea HitArea { get; init; }
    public required IEnumerable<EUnitEffect> Effects { get; init; }
    public RecursiveMetaDefinition<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Rog>? FollowUp { get; init; }
    public RecursiveMetaDefinition<IRoveggi<uTargetChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Bool>>? CustomTargetSelector { get; init; }
    public RecursiveMetaDefinition<IRoveggi<uSourceChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, Bool>>? CustomSourceSelector { get; init; }
    public RecursiveMetaDefinition<Rog>? EnvironmentPremod { get; init; }
}