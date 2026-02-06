namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using System.Diagnostics;
using Roveggi;
using Rovetus.Constructs;
using Rovetus.Constructs.EffectTypes;
using u.Constructs.Ability;
using u.Constructs.Ability.Types;
using u.Constructs.EffectTypes;
using u.Config;
using u.Identifier;
using Core = Core.Syntax.Core;
using Infinite = Syntax.Infinite;

public abstract record SourcedAbility : IAbility
{
    public required AbilityHitArea HitArea { get; init; }
    public required IEnumerable<EUnitEffect> Effects { get; init; }
    public RecursiveMetaDefinition<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Rog>? FollowUp { get; init; }
    public RecursiveMetaDefinition<IRoveggi<uTargetChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Bool>>? CustomTargetSelector { get; init; }
    public RecursiveMetaDefinition<IRoveggi<uSourceChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, Bool>>? CustomSourceSelector { get; init; }
    public RecursiveMetaDefinition<Rog>? EnvironmentPremod { get; init; }

    public IRoveggi<uAbility> ToRoveggi() =>
        new Roveggi<uSourcedAbility>()
            .WithComponent(
            uSourcedAbility.TYPE, this switch
            {
                AttackAbility => new Roveggi<uAttack>(),
                DefenseAbility => new Roveggi<uDefense>(),
                _ => throw new UnreachableException("all cases handled"),
            })
            .WithComponent(uAbility.ENVIRONMENT_PREMOD, MetaFunction<Rog>.Static(EnvironmentPremod.NullToNone().Or(_ => Core.kNollaFor<Rog>())))
            .WithComponent(
            uSourcedAbility.EFFECTS, Effects.Map(
                effect =>
                    ((IRoveggi<uUnitEffectType>)(effect switch
                    {
                        EUnitEffect.Damage => new Roveggi<uDamageEffect>(),
                        EUnitEffect.Shock => new Roveggi<uShockEffect>(),
                        EUnitEffect.Immobile => new Roveggi<uImmobileEffect>(),
                        EUnitEffect.Slow => new Roveggi<uSlowEffect>(),
                        EUnitEffect.Block => new Roveggi<uBlockEffect>(),
                        EUnitEffect.Guard => new Roveggi<uBlockEffect>(),
                        _ => throw new UnreachableException("all cases handled"),
                    })))
                .rMulti())
            .WithComponent(
            uSourcedAbility.SOURCE_SELECTOR, MetaFunction<IRoveggi<uSourceChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, Bool>>.Static(
            CustomSourceSelector.NullToNone()
                .Or(
                (_, iChecks) =>
                    Core.kMetaFunction<IRoveggi<uUnitIdentifier>, Bool>(
                    [iChecks],
                    _ => iChecks.kRef().kGetRovi(uCheckable.PASSED)))))
            .WithComponent(
            uSourcedAbility.TARGET_SELECTOR, MetaFunction<IRoveggi<uTargetChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Bool>>.Static(
            CustomTargetSelector.NullToNone()
                .Or(
                (_, iChecks) =>
                    Core.kMetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Bool>(
                    [iChecks],
                    (_, _) => iChecks.kRef().kGetRovi(uCheckable.PASSED)))))
            .WithComponent(
            uSourcedAbility.HIT_AREA, new Multi<IRoveggi<uHexOffset>>(
            HitArea._coordinates.Elements.Map(
            hexPos =>
                new Roveggi<uHexOffset>()
                    .WithComponent(uHexCoordinates.R, hexPos.R)
                    .WithComponent(uHexCoordinates.U, hexPos.U)
                    .WithComponent(uHexCoordinates.D, hexPos.D)
                    .AsSome())))
            .WithComponent(uSourcedAbility.FOLLOWUP, MetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Rog>.Static(FollowUp.NullToNone().Or((_, _, _) => Core.kNollaFor<Rog>())));
}