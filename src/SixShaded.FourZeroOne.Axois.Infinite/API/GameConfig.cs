namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using System.Diagnostics;
using Roveggi;
using u.Constructs;
using u.Constructs.EffectTypes;
using u.Constructs.Ability;
using u.Constructs.Ability.Types;
using u.Constructs.EffectTypes;
using u.Config;
using u.Identifier;
using Core = Core.Syntax.Core;
using Infinite = Syntax.Infinite;
using FZOSpec;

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
            if (playerIdMap.TryAdd(player.Id, playerIdMap.Count + 1))
                players.Add(player);
        }
        return new Roveggi<uGameConfiguration>()
            .WithComponent(uGameConfiguration.PLAYERS, new Multi<IRoveggi<uPlayerDeclaration>>(players.Map(x => x.ToRoveggi().AsSome())))
            .WithComponent(uGameConfiguration.MAP, Arena.ToRoveggi(playerIdMap))
            .WithComponent(uGameConfiguration.MODIFIERS, new Multi<MetaFunction<Rog>>(Modifiers.NullToNone().Or([]).Map(definition => MetaFunction<Rog>.Static(definition).AsSome())));
    }

    public IMemoryFZO WriteToMemory(IMemoryFZO memory) => memory.WithOperation(new EMemoryOperation.WriteObjects()
    {
        Writes = [(new Roveggi<u.Anchors.uConfigAnchor>().Rovedanggi(), ToRoveggi()).Tiple()]
    });
    public IStateFZO.IOrigin ToStateOrigin(IMemoryFZO memory) => new Origin(Infinite.Main(), WriteToMemory(memory));

    private record Origin(Kor Program, IMemoryFZO InitialMemory) : IStateFZO.IOrigin
    { }
}