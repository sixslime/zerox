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

public abstract record UnsourcedAbility : IAbility
{
    public required RecursiveMetaDefinition<Rog> Action { get; init; }
    public RecursiveMetaDefinition<Rog>? EnvironmentPremod { get; init; }

    public IRoveggi<uAbility> ToRoveggi() =>
        new Roveggi<uUnsourcedAbility>()
            .WithComponent(
            uUnsourcedAbility.TYPE, this switch
            {
                UtilityAbility => new Roveggi<uUtility>(),
                _ => throw new UnreachableException("all cases handled"),
            })
            .WithComponent(uAbility.ENVIRONMENT_PREMOD, MetaFunction<Rog>.Static(EnvironmentPremod.NullToNone().Or(_ => Core.kNollaFor<Rog>())))
            .WithComponent(uUnsourcedAbility.ACTION, MetaFunction<Rog>.Static(Action));
}