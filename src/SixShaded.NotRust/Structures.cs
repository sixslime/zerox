using System.Collections;

namespace SixShaded.NotRust;

using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;

// DEV: so what if we made the default IPStructures read-only (out T),
// then made a "handle" to mutate it, with that handle being 'in T'.
public delegate T Updater<T>(T original);

// MUST: methods that start with '_' must return the instatiating type.
// is this dumb as shit? yes. is it kinda cool? in my head and in my head only.
public interface IHasElements<out T>
{
    public int Count { get; }
    public IEnumerable<T> Elements { get; }
    public IReadOnlyCollection<T> AsReadOnlyCollection();
}

public interface IEntryAddable<in T>
{
    public IEntryAddable<T> _WithEntries(IEnumerable<T> entries);
}

public interface IEntryRemovable<in T>
{
    public IEntryRemovable<T> _WithoutEntries(IEnumerable<T> entries);
}

public interface IIndexReadable<in I, out T>
{
    public IOption<T> At(I index);
}
public interface IIndexReadableInfallible<in I, out T>
{
    public T At(I index);
}

public interface IMergable<in U>
    where U : IMergable<U>
{
    public IMergable<U> _MergedWith(U union);
}

public interface IIntersectable<in U>
    where U : IIntersectable<U>
{
    public IIntersectable<U> _IntersectedWith(U intersection);
    public IIntersectable<U> _InversectedWith(U intersection);
}

public interface IPMap<K, T> : IHasElements<ITiple<K, T>>, IEntryAddable<ITiple<K, T>>, IEntryRemovable<K>, IIndexReadable<K, T>, IMergable<IPMap<K, T>>
{
    public IReadOnlyDictionary<K, T> AsReadOnlyDictionary();
}

public interface IPSet<T> : IHasElements<T>, IEntryAddable<T>, IEntryRemovable<T>, IIndexReadableInfallible<T, bool>, IMergable<IPSet<T>>, IIntersectable<IPSet<T>>
{
    public IReadOnlySet<T> AsReadOnlySet();
}

public interface IPSequence<T> : IHasElements<T>, IIndexReadable<Index, T>, IEntryAddable<ITiple<Index, T>>, IEntryAddable<T>, IMergable<IPSequence<T>>, IEntryRemovable<int>
{
    public IPSequence<T> _WithInsertionAt(int index, IEnumerable<T> items);
    public IReadOnlyList<T> AsReadOnlyList();
}

public interface IPStack<T> : IEntryAddable<T>, IIndexReadable<int, IPStack<T>>, IHasElements<T>
{
    public IOption<T> TopValue { get; }
}

public static class SelfTypeAssumption
{
    public static Self WithEntries<Self, T>(this Self s, IEnumerable<T> values)
        where Self : IEntryAddable<T> =>
        (Self)s._WithEntries(values);

    public static Self WithEntries<Self, T>(this Self s, params T[] values)
        where Self : IEntryAddable<T> =>
        s.WithEntries((IEnumerable<T>)values);

    public static Self WithoutEntries<Self, T>(this Self s, IEnumerable<T> values)
        where Self : IEntryRemovable<T> =>
        (Self)s._WithoutEntries(values);

    public static Self WithoutEntries<Self, T>(this Self s, params T[] values)
        where Self : IEntryRemovable<T> =>
        s.WithoutEntries((IEnumerable<T>)values);

    //CHECK: type restrictions might be silly here
    public static Self MergedWith<Self, T>(this Self s, T other)
        where Self : IMergable<T>, T
        where T : IMergable<T> =>
        (Self)s._MergedWith(other);

    public static Self IntersectedWith<Self, T>(this Self s, T other)
        where Self : IIntersectable<T>, T
        where T : IIntersectable<T> =>
        (Self)s._IntersectedWith(other);

    public static Self InversectedWith<Self, T>(this Self s, T other)
        where Self : IIntersectable<T>, T
        where T : IIntersectable<T> =>
        (Self)s._InversectedWith(other);

    public static Self WithInsertionAt<Self, T>(this Self s, int index, IEnumerable<T> values)
        where Self : IPSequence<T> =>
        (Self)s._WithInsertionAt(index, values);

    public static Self WithInsertionAt<Self, T>(this Self s, int index, params T[] values)
        where Self : IPSequence<T> =>
        s.WithInsertionAt(index, (IEnumerable<T>)values);
}

public static class StructureExtensions
{
    public static IEnumerable<IPStack<T>> SubStacks<T>(this IPStack<T> stack)
    {
        for (var link = stack.AsSome(); link.Check(out var substack) && substack.Count > 0; link = substack.At(1))
            yield return substack;
    }

    public static IPStack<T> MapTopValue<T>(this IPStack<T> stack, Func<T, T> function) =>
        stack.TopValue.Check(out var top)
            ? stack.At(1).Expect("TopValue implies At(1)").WithEntries(function(top))
            : stack;

    public static RecursiveEvalTree<O, T> RecursiveEvalTree<O, T>(this O root, Func<O, IResult<T, IEnumerable<O>>> resolveFunc, Func<O, IEnumerable<T>, T> combineFunc) => new(root, resolveFunc, combineFunc);

    public static IOption<V> At<K, V>(this IDictionary<K, V> dict, K key) =>
        dict.TryGetValue(key, out var v)
            ? v.AsSome()
            : new None<V>();

    public static IPMap<K, T> WithEntryOrUpdate<K, T>(this IPMap<K, T> map, K key, Func<T> entry, Func<T, T> update) =>
        (map.At(key).Check(out var v))
            ? map.WithEntries((key, update(v)).Tiple())
            : map.WithEntries((key, entry()).Tiple());
    public static PSequence<T> ToPSequence<T>(this IEnumerable<T> enumerable) => new PSequence<T>().WithEntries(enumerable);
    public static List<T> ToMutList<T>(this IEnumerable<T> enumerable) => new(enumerable);

    public static PMap<K, T> ToPMap<K, T>(this IEnumerable<ITiple<K, T>> enumerable)
        where K : notnull =>
        new PMap<K, T>().WithEntries(enumerable);

    public static PMap<K, T> ToPMap<K, T>(this IEnumerable<(K, T)> enumerable)
        where K : notnull =>
        new PMap<K, T>().WithEntries(enumerable.Map(x => x.Tiple()));

    public static PMap<K, V> ToPMap<K, V>(this Dictionary<K, V> dict)
        where K : notnull =>
        new PMap<K, V>(dict);
    public static PSet<T> ToPSet<T>(this IEnumerable<T> enumerable) => new PSet<T>().WithEntries(enumerable);
    public static PStack<T> ToPStack<T>(this IEnumerable<T> enumerable) => new PStack<T>().WithEntries(enumerable);
    public static PStack<T> NewFromTop<T>(this IPStack<T> stack) => stack.TopValue.Check(out var v) ? new PStack<T>().WithEntries(v) : new();
    public static CachingEnumerable<T> Caching<T>(this IEnumerable<T> enumerable) => new(enumerable);
    public static T[] ToArr<T>(this IHasElements<T> collection)
    {
        var o = new T[collection.Count];
        int i = 0;
        foreach (var e in collection.Elements)
            o[i++] = e;
        return o;
    }
}

public static class StructureICast
{
    public static IPStack<T> I<T>(this IPStack<T> s) => s;
    public static IPSequence<T> I<T>(this IPSequence<T> s) => s;
    public static IPSet<T> I<T>(this IPSet<T> s) => s;
    public static IPMap<K, V> I<K, V>(this IPMap<K, V> s) => s;
}

// DEV/FIXME: temporary bare-functionality inneficient implementations.

public class PMap<K, T>() : IPMap<K, T>
    where K : notnull
{
    private readonly Dictionary<K, T> _dict = new(0);

    public PMap(Dictionary<K, T> dict) : this()
    {
        _dict = dict;
    }

    public IReadOnlyDictionary<K, T> AsReadOnlyDictionary() => new ReadOnlyDictionaryWrapper(this);
    public override bool Equals(object? obj) => obj is IPMap<K, T> other && other.Count == Count && other.Elements.Intersect(Elements).Count() == Count;

    public override int GetHashCode()
    {
        if (Count == 0) return 0.GetHashCode();
        var arr = Elements.ToArray();
        return HashCode.Combine(arr[Math.Abs(arr[0].GetHashCode() + 2) % arr.Length], Count);
    }

    public override string ToString() => $"PMap[{string.Join(", ", Elements)}]";
    public int Count => _dict.Count;
    public IEnumerable<ITiple<K, T>> Elements => _dict.Map(x => (x.Key, x.Value).Tiple());
    public IReadOnlyCollection<ITiple<K, T>> AsReadOnlyCollection() => new ReadOnlyDictionaryWrapper(this);
    public IOption<T> At(K index) => _dict.TryGetValue(index, out var v) ? v.AsSome() : new None<T>();

    IMergable<IPMap<K, T>> IMergable<IPMap<K, T>>._MergedWith(IPMap<K, T> union)
    {
        var ndict = new Dictionary<K, T>(_dict);
        foreach (var e in union.Elements) ndict[e.A] = e.B;
        return new PMap<K, T>(ndict);
    }

    IEntryAddable<ITiple<K, T>> IEntryAddable<ITiple<K, T>>._WithEntries(IEnumerable<ITiple<K, T>> entries)
    {
        var ndict = new Dictionary<K, T>(_dict);
        foreach (var e in entries) ndict[e.A] = e.B;
        return new PMap<K, T>(ndict);
    }

    IEntryRemovable<K> IEntryRemovable<K>._WithoutEntries(IEnumerable<K> entries)
    {
        var ndict = new Dictionary<K, T>(_dict);
        foreach (var r in entries) _ = ndict.Remove(r);
        return new PMap<K, T>(ndict);
    }

    private class ReadOnlyDictionaryWrapper(PMap<K, T> implementation) : IReadOnlyDictionary<K, T>, IReadOnlyCollection<ITiple<K, T>>
    {
        private readonly PMap<K, T> _implementation = implementation;
        IEnumerator<ITiple<K, T>> IEnumerable<ITiple<K, T>>.GetEnumerator() => _implementation.Elements.GetEnumerator();
        IEnumerator<KeyValuePair<K, T>> IEnumerable<KeyValuePair<K, T>>.GetEnumerator() => _implementation.Elements.Map(x => x.ToKeyValuePair()).GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => _implementation.Elements.Map(x => x.ToKeyValuePair()).GetEnumerator();
        int IReadOnlyCollection<KeyValuePair<K, T>>.Count => _implementation.Count;
        bool IReadOnlyDictionary<K, T>.ContainsKey(K key) => _implementation.At(key).IsSome();
        bool IReadOnlyDictionary<K, T>.TryGetValue(K key, [MaybeNullWhen(false)] out T value) => _implementation.At(key).Check(out value);
        T IReadOnlyDictionary<K, T>.this[K key] => _implementation.At(key).Expect(() => new KeyNotFoundException());
        IEnumerable<K> IReadOnlyDictionary<K, T>.Keys => _implementation.Elements.Map(x => x.A);
        IEnumerable<T> IReadOnlyDictionary<K, T>.Values => _implementation.Elements.Map(x => x.B);
        int IReadOnlyCollection<ITiple<K, T>>.Count => _implementation.Count;
    }
}

public class PSet<T>() : IPSet<T>
{
    private readonly HashSet<T> _set = new(0);

    public PSet(HashSet<T> set) : this()
    {
        _set = set;
    }

    public IReadOnlySet<T> AsReadOnlySet() => new ReadOnlySetWrapper(this);
    public override bool Equals(object? obj) => obj is IPSet<T> other && other.Count == Count && other.Elements.Intersect(Elements).Count() == Count;

    public override int GetHashCode()
    {
        if (Count == 0) return 0.GetHashCode();
        var arr = Elements.ToArray();
        return HashCode.Combine(arr[Math.Abs(arr[0]!.GetHashCode() + 2) % arr.Length], Count);
    }

    public int Count => _set.Count;
    public IEnumerable<T> Elements => _set;
    public IReadOnlyCollection<T> AsReadOnlyCollection() => AsReadOnlySet();
    public bool At(T index) => _set.Contains(index);

    IMergable<IPSet<T>> IMergable<IPSet<T>>._MergedWith(IPSet<T> union)
    {
        var nset = new HashSet<T>(_set);
        nset.UnionWith(union.Elements);
        return new PSet<T>(nset);
    }

    IEntryAddable<T> IEntryAddable<T>._WithEntries(IEnumerable<T> entries)
    {
        var nset = new HashSet<T>(_set);
        nset.UnionWith(entries);
        return new PSet<T>(nset);
    }

    IEntryRemovable<T> IEntryRemovable<T>._WithoutEntries(IEnumerable<T> entries)
    {
        var nset = new HashSet<T>(_set);
        nset.ExceptWith(entries);
        return new PSet<T>(nset);
    }

    IIntersectable<IPSet<T>> IIntersectable<IPSet<T>>._IntersectedWith(IPSet<T> intersection)
    {
        var nset = new HashSet<T>(_set);
        nset.IntersectWith(intersection.Elements);
        return new PSet<T>(nset);
    }

    IIntersectable<IPSet<T>> IIntersectable<IPSet<T>>._InversectedWith(IPSet<T> intersection)
    {
        var nset = new HashSet<T>(_set);
        nset.SymmetricExceptWith(intersection.Elements);
        return new PSet<T>(nset);
    }
    private class ReadOnlySetWrapper(PSet<T> implementation) : IReadOnlySet<T>
    {
        private readonly PSet<T> _implementation = implementation;
        public IEnumerator<T> GetEnumerator() => _implementation.Elements.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public int Count => _implementation.Count;
        public bool Contains(T item) => _implementation.At(item);

        public bool IsProperSubsetOf(IEnumerable<T> other) => _implementation._set.IsProperSubsetOf(other);

        public bool IsProperSupersetOf(IEnumerable<T> other) => _implementation._set.IsProperSupersetOf(other);

        public bool IsSubsetOf(IEnumerable<T> other) => _implementation._set.IsSubsetOf(other);

        public bool IsSupersetOf(IEnumerable<T> other) => _implementation._set.IsSupersetOf(other);

        public bool Overlaps(IEnumerable<T> other) => _implementation._set.Overlaps(other);

        public bool SetEquals(IEnumerable<T> other) => _implementation._set.SetEquals(other);
    }
}

public class PSequence<T>() : IPSequence<T>
{
    private readonly CachingEnumerable<T> _list = new([], 0);

    public PSequence(IEnumerable<T> values) : this()
    {
        _list = new(values);
    }

    public override string ToString() => $"PSeq[{string.Join(", ", Elements)}]";
    public override bool Equals(object? obj) => obj is IPSequence<T> other && other.Count == Count && other.Elements.SequenceEqual(Elements);
    public override int GetHashCode() => _list.GetHashCode();
    public int Count => _list.CountAndCache();
    public IEnumerable<T> Elements => _list;
    public IOption<T> At(Index index) => _list.At(index);
    IMergable<IPSequence<T>> IMergable<IPSequence<T>>._MergedWith(IPSequence<T> union) => this.WithEntries(union.Elements);

    IEntryAddable<ITiple<Index, T>> IEntryAddable<ITiple<Index, T>>._WithEntries(IEnumerable<ITiple<Index, T>> entries)
    {
        var nlist = new List<T>(_list);
        foreach (var t in entries) nlist[t.A] = t.B;
        return new PSequence<T>(nlist);
    }

    IEntryAddable<T> IEntryAddable<T>._WithEntries(IEnumerable<T> entries) => new PSequence<T>(_list.Also(entries));

    IEntryRemovable<int> IEntryRemovable<int>._WithoutEntries(IEnumerable<int> entries)
    {
        HashSet<int> exclusions = new(entries.Where(x => x >= 0));
        return new PSequence<T>(_list.WhereIndex(x => !exclusions.Contains(x)));
    }

    IPSequence<T> IPSequence<T>._WithInsertionAt(int index, IEnumerable<T> items)
    {
        var nlist = new List<T>(_list);
        nlist.InsertRange(index, items);
        return new PSequence<T>(nlist);
    }

    public IReadOnlyList<T> AsReadOnlyList() => _list;
    public IReadOnlyCollection<T> AsReadOnlyCollection() => _list;
}

public class PStack<T>() : IPStack<T>
{
    private readonly IOption<IPStack<T>> _link = new None<IPStack<T>>();

    private PStack(T value, IPStack<T> link, int height) : this()
    {
        TopValue = value.AsSome();
        _link = link.AsSome();
        Count = height;
    }

    public override string ToString() => $"PStack[{string.Join(", ", Elements)}]";

    public override bool Equals(object? obj)
    {
        if (obj is not IPStack<T> other) return false;
        if (other.Count != Count) return false;
        foreach (var (a, b) in this.SubStacks().ZipShort(other.SubStacks()))
        {
            if (ReferenceEquals(a, b)) return true;
            if (!a.TopValue.Equals(b.TopValue)) return false;
        }
        return true;
    }

    public override int GetHashCode() => HashCode.Combine(Count, TopValue);

    private IOption<IPStack<T>> RecursiveAt(int index) =>
        index < 0
            ? this.AsNone()
            : index == 0
                ? this.AsSome()
                : _link.RemapAs(x => x.At(index - 1)).Press();

    public IEnumerable<T> Elements => this.SubStacks().Map(x => x.TopValue.Unwrap());
    public int Count { get; private init; }
    public IOption<T> TopValue { get; private init; } = new None<T>();
    public IReadOnlyCollection<T> AsReadOnlyCollection() => new ReadOnlyCollectionWrapper(this);

    public IOption<IPStack<T>> At(int index)
    {
        if (index == 1) return _link;
        IOption<IPStack<T>> o = this.AsSome();
        while (index > 0 && o.Check(out var stack))
        {
            o = stack.At(1);
            index--;
        }
        return index >= 0 ? o : new None<PStack<T>>();
    }

    IEntryAddable<T> IEntryAddable<T>._WithEntries(IEnumerable<T> entries)
    {
        var o = this;
        foreach ((int i, var v) in entries.Enumerate()) o = new(v, o, Count + i + 1);
        return o;
    }

    private class ReadOnlyCollectionWrapper(PStack<T> implementation) : IReadOnlyCollection<T>
    {
        private readonly PStack<T> _implementation = implementation;
        public IEnumerator<T> GetEnumerator() => _implementation.Elements.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        public int Count => _implementation.Count;
    }
}

public class CachingEnumerable<T> : IIndexReadable<Index, T>, IReadOnlyList<T>
{
    private readonly List<T> _list;
    private int _cachedIndex = -1;
    private IEnumerator<T>? _iter;
    private int _count;

    public CachingEnumerable(IEnumerable<T> enumerable, int initialCapacity)
    {
        _iter = enumerable.GetEnumerator();
        _list = new(initialCapacity);
    }

    public CachingEnumerable(IEnumerable<T> enumerable)
    {
        _iter = enumerable.GetEnumerator();
        _list = new();
    }

    public bool IsFullyCached => _iter is null;
    public int CachedIndex => _cachedIndex;

    public int CountAndCache()
    {
        if (_iter is not null)
        {
            while (_iter.MoveNext()) _list.Add(_iter.Current);
            _list.TrimExcess();
            _iter.Dispose();
            _iter = null;
            _cachedIndex = _list.Count - 1;
        }
        return _list.Count;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not IEnumerable<T> other) return false;
        CountAndCache();
        return _list.SequenceEqual(other);
    }

    public override int GetHashCode()
    {
        CountAndCache();
        var hash = new HashCode();
        hash.Add(_list.Count);
        for (int i = 0; i < _list.Count; i += 2 + (i - 1))
        {
            hash.Add(_list[i]);
        }
        return hash.ToHashCode();
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0;; i++)
        {
            if (i <= _cachedIndex)
            {
                yield return _list[i];
            }
            else if (_iter is not null && _iter.MoveNext())
            {
                _cachedIndex++;
                _list.Add(_iter.Current);
                yield return _iter.Current;
            }
            else
            {
                if (!IsFullyCached)
                {
                    _iter?.Dispose();
                    _iter = null;
                    _list.TrimExcess();
                }
                yield break;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public IOption<T> At(Index index)
    {
        if (index.IsFromEnd)
        {
            CountAndCache();
            try { return _list[index].AsSome(); }
            catch
            {
                return new None<T>();
            }
        }
        while (_cachedIndex < index.Value && _iter is not null)
        {
            if (!_iter.MoveNext()) return new None<T>();
            _cachedIndex++;
            _list.Add(_iter.Current);
        }
        try
        {
            return _list[index].AsSome();
        }
        catch { return new None<T>(); }
    }

    int IReadOnlyCollection<T>.Count => CountAndCache();
    T IReadOnlyList<T>.this[int index] => At(index).Expect(() => new IndexOutOfRangeException());
}

public class RecursiveEvalTree<O, T>
{
    public readonly IOption<RecursiveEvalTree<O, T>[]> Branches;
    public readonly T Evaluation;
    public readonly O Object;

    public RecursiveEvalTree(O root, Func<O, IResult<T, IEnumerable<O>>> resolveFunc, Func<O, IEnumerable<T>, T> combineFunc)
    {
        Object = root;
        if (resolveFunc(root).Split(out Evaluation, out var branches))
        {
            Branches = Branches.None();
        }
        else
        {
            var branchArr =
                branches.Map(obj => new RecursiveEvalTree<O, T>(obj, resolveFunc, combineFunc))
                    .ToArray();
            Branches = branchArr.AsSome();
            Evaluation = combineFunc(root, branchArr.Map(x => x.Evaluation));
        }
    }
}