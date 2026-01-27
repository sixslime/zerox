namespace SixShaded.FourZeroOne.FZOSpec;

using System.Diagnostics.CodeAnalysis;

public readonly struct MemoryFZOUniversalHash
{
    public int Value { get; }
    public MemoryFZOUniversalHash(IMemoryFZO memory)
    {
        var o = new HashCode();
        var objList = memory.Objects.ToMutList();
        o.Add(objList.Count);
        o.Add(memory.MellsanoMutes.Count);
        o.Add(memory.Mellsanos.Count);
        for (int i = objList.Count - 1; i >= 0; i = (i/2) - 1)
        {
            o.Add(objList[i]);
        }
        Value = o.ToHashCode();
    }

    public override int GetHashCode() => Value;
}