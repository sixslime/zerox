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

public record Player
{
    public required string Id { get; init; }
    public required int HandSize { get; init; }
    public required IEnumerable<IAbility> Deck { get; init; }
    public required IEnumerable<PlayerModifier> Modifiers { get; init; }
    public required int PerspectiveRotation { get; init; }

    public IRoveggi<uPlayerDeclaration> ToRoveggi() =>
        new Roveggi<uPlayerDeclaration>()
            .WithComponent(uPlayerDeclaration.PERSPECTIVE_ROTATION, PerspectiveRotation)
            .WithComponent(uPlayerDeclaration.HAND_SIZE, HandSize)
            .WithComponent(
            uPlayerDeclaration.MODIFIERS, new Multi<MetaFunction<IRoveggi<uPlayerIdentifier>, Rog>>(
            Modifiers
                .Map(playerMod => MetaFunction<IRoveggi<uPlayerIdentifier>, Rog>.Static(playerMod.Definition).AsSome())))
            .WithComponent(uPlayerDeclaration.DECK, new Multi<IRoveggi<uAbility>>(Deck.Map(abilityObj => abilityObj.ToRoveggi().AsSome())));
}