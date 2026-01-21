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
        throw new NotImplementedException();
    }

    public FZOSpec.IMemoryFZO WriteToMemory(FZOSpec.IMemoryFZO memory) => memory.WithObjects([(new Roveggi<u.Anchors.uConfigAnchor>().Rovedanggi(), ToRoveggi()).Tiple()]);
}