namespace SixShaded.FourZeroOne.Axois.Infinite.Korvessas.Game;

using u.Constructs.Move;
using u.Identifier;
using u.Data;
using u.Constructs.Resolved;
using u.Constructs;
using u;
using HexIdent = IRoveggi<u.Identifier.uHexIdentifier>;
using PlayerIdent = IRoveggi<u.Identifier.uPlayerIdentifier>;
using UnitIdent = IRoveggi<u.Identifier.uUnitIdentifier>;
using Core = Core.Syntax.Core;
using Infinite = Syntax.Infinite;
using u.Constructs.EffectTypes;

public record DoUnitEffectCycle(IKorssa<PlayerIdent> player) : Korvessa<PlayerIdent, Rog>(player)
{
    protected override RecursiveMetaDefinition<PlayerIdent, Rog> InternalDefinition() =>
        (_, iPlayer) =>
            Infinite.AllUnits
                .kMap(
                iUnit =>
                    Core.kMulti<Rog>(
                    new()
                    {
                        iUnit.kRef()
                            .kSafeUpdate(
                            iUnitData =>
                                Core.kSubEnvironment<IRoveggi<uUnitData>>(
                                new()
                                {
                                    Environment =
                                    [
                                        // DEV: probably more robust if we use indicies for iInflictedEffects
                                        iUnitData.kRef()
                                            .kGetRovi(uUnitData.EFFECTS)
                                            .kWhere(
                                            iEffect =>
                                                iEffect.kRef()
                                                    .kGetRovi(uUnitEffect.INFLICTED_BY)
                                                    .kEquals(iPlayer.kRef()))
                                            .kAsVariable(out var iInflictedEffects),
                                        iUnitData.kRef()
                                            .kGetRovi(uUnitData.EFFECTS)
                                            .kMapWithIndex(
                                            (iEffect, iIndex) =>
                                                iEffect.kRef()
                                                    .kIsType<uBlockEffect>()
                                                    .kKeepNolla(() => iIndex.kRef()))
                                            .kClean()
                                            .kAsVariable(out var iBlockIndicies),
                                        iInflictedEffects.kRef()
                                            .kWhere(
                                            iEffect =>
                                                iEffect.kRef()
                                                    .kGetRovi(uUnitEffect.TYPE)
                                                    .kIsType<uDamageEffect>()
                                                    .kExists())
                                            .kCount()
                                            .kAsVariable(out var iAttemptedDamage),
                                        iBlockIndicies.kRef()
                                            .kCount()
                                            .kAtMost(iAttemptedDamage.kRef())
                                            .kAsVariable(out var iBlockedDamage),
                                    ],
                                    Value =
                                        iUnitData.kRef()
                                            .kSafeUpdateRovi(
                                            uUnitData.HP,
                                            iHp =>
                                                iHp.kRef()
                                                    .kSubtract(
                                                    iAttemptedDamage.kRef()
                                                        .kSubtract(iBlockedDamage.kRef())))
                                            .kSafeUpdateRovi(
                                            uUnitData.EFFECTS,
                                            iEffects =>
                                                Core.kSubEnvironment<IMulti<IRoveggi<uUnitEffect>>>(
                                                new()
                                                {
                                                    Environment =
                                                    [
                                                        iBlockIndicies.kRef()
                                                            .kGetSlice(1.kFixed().kRangeTo(iBlockedDamage.kRef()))
                                                            .kAsVariable(out var iConsumedBlocks),
                                                    ],
                                                    Value =
                                                        iEffects.kRef()
                                                            .kMapWithIndex(
                                                            (iEffect, iIndex) =>
                                                                iConsumedBlocks.kRef()
                                                                    .kContains(iIndex.kRef())
                                                                    .kIfTrue<IRoveggi<uUnitEffect>>(
                                                                    new()
                                                                    {
                                                                        Then = Core.kNollaFor<IRoveggi<uUnitEffect>>(),
                                                                        Else =
                                                                            iInflictedEffects.kRef()
                                                                                .kContains(iEffect.kRef())
                                                                                .kIfTrue<IRoveggi<uUnitEffect>>(
                                                                                new()
                                                                                {
                                                                                    Then = Core.kNollaFor<IRoveggi<uUnitEffect>>(),
                                                                                    Else = iEffect.kRef(),
                                                                                }),
                                                                    }))
                                                            .kClean(),
                                                })),
                                })),
                        iUnit.kRef()
                            .kRead()
                            .kGetRovi(uUnitData.HP)
                            .kIsGreaterThan(0.kFixed())
                            .kNot()
                            .kIfTrue<Rog>(
                            new()
                            {
                                Then = iUnit.kRef().kDoEliminate(),
                                Else = Core.kNollaFor<Rog>(),
                            }),
                    }));
}