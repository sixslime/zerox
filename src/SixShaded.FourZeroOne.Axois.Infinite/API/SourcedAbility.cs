namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using u.Constructs.Ability;
using u.Identifier;
public abstract record SourcedAbility : IAbility
{
    public required AbilityHitArea HitArea { get; init; }
    public required IEnumerable<EUnitEffect> Effects { get; init; }
    public MetaDefinition<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Rog>? FollowUp { get; init; }
    public Func<DynamicRoda<IRoveggi<uTargetChecks>>, MetaDefinition<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Bool>>? CustomTargetSelector { get; init; }
    public Func<DynamicRoda<IRoveggi<uSourceChecks>>, MetaDefinition<IRoveggi<uUnitIdentifier>, Bool>>? CustomSourceSelector { get; init; }
}