namespace SixShaded.Matrim.Server;

using System.Collections;

public class TurnSelections(int[][] selections) : IReadOnlyList<int[]>
{
    private readonly int[][] _selections = selections;
    public int[] this[int index] => (int[])_selections[index].Clone();
    public static implicit operator TurnSelections(int[][] array) => new(array);
    public static implicit operator int[][](TurnSelections obj) => obj.Enumerable().ToArray();
    public IEnumerator<int[]> GetEnumerator() => Enumerable().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public int Count => _selections.Length;
    private IEnumerable<int[]> Enumerable() => _selections.Map(x => (int[])x.Clone());
}