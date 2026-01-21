namespace SixShaded.FourZeroOne.Axois.Infinite.API;

using System.Diagnostics;
using u.Identifier;
using u.Config;
using u.Constructs.HexTypes;
using u.Constructs;

public record Arena
{
    /// <summary>
    ///     Starts at (0, 0, 0).
    ///     Each char is right-down (1, -1, 0).
    ///     Each line is down (0, -1, 1).
    /// </summary>
    public required string Layout { get; init; }

    public required Dictionary<char, EHexType> Key { get; init; }

    public IRoveggi<uMapDeclaration> ToRoveggi(IDictionary<string, int> playerIdMap)
    {
        List<ITiple<IRoveggi<uHexIdentifier>, IRoveggi<uHexType>>> hexEntries = new();
        List<ITiple<IRoveggi<uHexIdentifier>, IRoveggi<uPlayerIdentifier>>> spawnEntries = new();
        int line = -1;
        int col = -1;
        foreach (string l in Layout.Split('\n', '\r'))
        {
            line++;
            foreach (char c in l)
            {
                col++;
                if (!Key.TryGetValue(c, out var hex)) continue;
                var coord =
                    new Roveggi<uHexIdentifier>()
                        .WithComponent(uHexCoordinates.R, col)
                        .WithComponent(uHexCoordinates.U, -col - line)
                        .WithComponent(uHexCoordinates.U, line);
                IRoveggi<uHexType> hexType =
                    hex switch
                    {
                        EHexType.Open => new Roveggi<uOpenHex>(),
                        EHexType.Wall => new Roveggi<uWallHex>(),
                        EHexType.Control => new Roveggi<uControlHex>(),
                        EHexType.Base baseHex => new Roveggi<uBaseHex>().WithComponent(uBaseHex.OWNER, new Roveggi<uPlayerIdentifier>().WithComponent(uPlayerIdentifier.NUMBER, playerIdMap[baseHex.OwnerId])),
                        _ => throw new UnreachableException("all cases handled"),
                    };
                hexEntries.Add((coord, hexType).Tiple());
                if (hex.UnitSpawn is not null)
                {
                    var unitOwner = new Roveggi<uPlayerIdentifier>().WithComponent(uPlayerIdentifier.NUMBER, playerIdMap[hex.UnitSpawn]);
                    spawnEntries.Add((coord, unitOwner).Tiple());
                }
            }
        }
        return spawnEntries.AccumulateInto(
        hexEntries.AccumulateInto(
        (IRoveggi<uMapDeclaration>)new Roveggi<uMapDeclaration>(),
        (r, entry) => r.WithComponent(uMapDeclaration.HEXES.GenerateRovu(entry.A), entry.B)),
        (r, entry) => r.WithComponent(uMapDeclaration.UNIT_SPAWNS.GenerateRovu(entry.A), entry.B));
    }
}