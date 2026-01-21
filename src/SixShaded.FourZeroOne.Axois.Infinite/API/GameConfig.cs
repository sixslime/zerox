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

public sealed record GameConfig
{
    public required IEnumerable<Player> Players { get; init; }
    public required Arena Arena { get; init; }
    public IEnumerable<RecursiveMetaDefinition<Rog>>? Modifiers { get; init; }

    public IRoveggi<uGameConfiguration> ToRoveggi()
    {
        Dictionary<string, int> playerIdMap = new();
        List<Player> players = new();
        foreach (var player in Players)
        {
            if (playerIdMap.TryAdd(player.Id, playerIdMap.Count))
                players.Add(player);
        }
        var playerDeclarations =
            players.Map(
            playerObj =>
                new Roveggi<uPlayerDeclaration>()
                    .WithComponent(uPlayerDeclaration.PERSPECTIVE_ROTATION, playerObj.PerspectiveRotation)
                    .WithComponent(uPlayerDeclaration.HAND_SIZE, playerObj.HandSize)
                    .WithComponent(
                    uPlayerDeclaration.MODIFIERS, new Multi<MetaFunction<IRoveggi<uPlayerIdentifier>, Rog>>(
                    playerObj.Modifiers
                        .Map(definition => MetaFunction<IRoveggi<uPlayerIdentifier>, Rog>.Static(definition).AsSome())))
                    .WithComponent(
                    uPlayerDeclaration.DECK, new Multi<IRoveggi<uAbility>>(
                    playerObj.Deck.Map(
                    abilityObj =>
                        ((IRoveggi<uAbility>)(abilityObj switch
                        {
                            SourcedAbility sourcedObj =>
                                new Roveggi<uSourcedAbility>()
                                    .WithComponent(
                                    uSourcedAbility.TYPE, sourcedObj switch
                                    {
                                        AttackAbility => new Roveggi<uAttack>(),
                                        DefenseAbility => new Roveggi<uDefense>(),
                                        _ => throw new UnreachableException("all cases handled"),
                                    })
                                    .WithComponent(uAbility.ENVIRONMENT_PREMOD, MetaFunction<Rog>.Static(sourcedObj.EnvironmentPremod.NullToNone().Or(_ => Core.kNollaFor<Rog>())))
                                    .WithComponent(
                                    uSourcedAbility.EFFECTS, new Multi<IRoveggi<uUnitEffectType>>(
                                    sourcedObj.Effects.Map(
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
                                        })).AsSome())))
                                    .WithComponent(
                                    uSourcedAbility.SOURCE_SELECTOR, MetaFunction<IRoveggi<uSourceChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, Bool>>.Static(
                                    sourcedObj.CustomSourceSelector.NullToNone()
                                        .Or(
                                        (_, iChecks) =>
                                            Core.kMetaFunction<IRoveggi<uUnitIdentifier>, Bool>(
                                            [iChecks],
                                            _ => iChecks.kRef().kGetRovi(uCheckable.PASSED)))))
                                    .WithComponent(
                                    uSourcedAbility.TARGET_SELECTOR, MetaFunction<IRoveggi<uTargetChecks>, MetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Bool>>.Static(
                                    sourcedObj.CustomTargetSelector.NullToNone()
                                        .Or(
                                        (_, iChecks) =>
                                            Core.kMetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Bool>(
                                            [iChecks],
                                            (_, _) => iChecks.kRef().kGetRovi(uCheckable.PASSED)))))
                                    .WithComponent(
                                    uSourcedAbility.HIT_AREA, new Multi<IRoveggi<uHexOffset>>(
                                    sourcedObj.HitArea._coordinates.Elements.Map(
                                    hexPos =>
                                        new Roveggi<uHexOffset>()
                                            .WithComponent(uHexCoordinates.R, hexPos.R)
                                            .WithComponent(uHexCoordinates.U, hexPos.U)
                                            .WithComponent(uHexCoordinates.D, hexPos.D)
                                            .AsSome())))
                                    .WithComponent(uSourcedAbility.FOLLOWUP, MetaFunction<IRoveggi<uUnitIdentifier>, IRoveggi<uUnitIdentifier>, Rog>.Static(sourcedObj.FollowUp.NullToNone().Or((_, _, _) => Core.kNollaFor<Rog>()))),
                            UnsourcedAbility unsourcedObj =>
                                new Roveggi<uUnsourcedAbility>()
                                    .WithComponent(
                                    uUnsourcedAbility.TYPE, unsourcedObj switch
                                    {
                                        UtilityAbility => new Roveggi<uUtility>(),
                                        _ => throw new UnreachableException("all cases handled"),
                                    })
                                    .WithComponent(uAbility.ENVIRONMENT_PREMOD, MetaFunction<Rog>.Static(unsourcedObj.EnvironmentPremod.NullToNone().Or(_ => Core.kNollaFor<Rog>())))
                                    .WithComponent(uUnsourcedAbility.ACTION, MetaFunction<Rog>.Static(unsourcedObj.Action)),
                        })).AsSome()))));
        
        throw new NotImplementedException();
    }

    public FZOSpec.IMemoryFZO WriteToMemory(FZOSpec.IMemoryFZO memory) => memory.WithObjects([(new Roveggi<u.Anchors.uConfigAnchor>().Rovedanggi(), ToRoveggi()).Tiple()]);
}