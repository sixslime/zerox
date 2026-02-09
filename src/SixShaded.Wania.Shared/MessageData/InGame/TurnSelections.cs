namespace SixShaded.Wania.Shared.MessageData.InGame;

using System.Collections;

/// <summary>
///     Castable from int[][].
/// </summary>
/// <param name="selections"></param>
public class TurnSelections(int[][] selections) : IReadOnlyList<int[]>
{
    internal readonly int[][] InternalArray = selections;
    public static implicit operator TurnSelections(int[][] array) => new(array);
    public static implicit operator int[][](TurnSelections obj) => obj.CopyingEnumerable().ToArray();
    private IEnumerable<int[]> CopyingEnumerable() => InternalArray.Map(x => (int[])x.Clone());
    public int[] this[int index] => (int[])InternalArray[index].Clone();
    public IEnumerator<int[]> GetEnumerator() => CopyingEnumerable().GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public int Count => InternalArray.Length;
}