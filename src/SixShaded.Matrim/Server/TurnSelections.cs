namespace SixShaded.Matrim.Server;

using System.Collections;

/// <summary>
/// Castable from int[][].
/// </summary>
/// <param name="selections"></param>
public class TurnSelections(int[][] selections) : IReadOnlyList<int[]>
{
    internal readonly int[][] InternalArray = selections;
    public int[] this[int index] => (int[])InternalArray[index].Clone();
    public static implicit operator TurnSelections(int[][] array) => new(array);
    public static implicit operator int[][](TurnSelections obj) => obj.CopyingEnumerable().ToArray();
    public IEnumerator<int[]> GetEnumerator() => CopyingEnumerable().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public int Count => InternalArray.Length;
    private IEnumerable<int[]> CopyingEnumerable() => InternalArray.Map(x => (int[])x.Clone());
}