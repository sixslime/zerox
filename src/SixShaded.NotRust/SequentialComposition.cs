namespace SixShaded.NotRust;

using System.Diagnostics;
using System.Reflection;

//DEV: this can probably be implemented way better.
// rn its full reliant on reflection.

public interface IIsSequentialComposition
{
    internal object? InternalCurrentComponent { get; }
    internal IOption<IIsSequentialComposition>? InternalNext { get; }
}

public interface ISequentialCompositionFinalNode;

public interface ISequentialCompositionNode<out T> : IIsSequentialComposition
{
    public T CurrentComponent { get; }
}

public interface ISequentialComposition<out T1> : ISequentialCompositionFinalNode, ISequentialCompositionNode<T1>;

public interface ISequentialComposition<out T1, out T2> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3, out T4> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3, T4>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3, out T4, out T5> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3, T4, T5>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3, out T4, out T5, out T6> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3, T4, T5, T6>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3, out T4, out T5, out T6, out T7> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7, T8>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7, T8, T9>> Next { get; }
}

public interface ISequentialComposition<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9, out T10> : ISequentialCompositionNode<T1>
{
    public IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7, T8, T9, T10>> Next { get; }
}

internal abstract record SequentialCompositionBase(object? InternalCurrentComponent, IOption<IIsSequentialComposition>? InternalNext) : IIsSequentialComposition;

internal record SequentialComposition<T1>(T1 CurrentComponent) : SequentialCompositionBase(CurrentComponent, null), ISequentialComposition<T1>;

internal record SequentialComposition<T1, T2>(T1 CurrentComponent, IOption<ISequentialComposition<T2>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2>;

internal record SequentialComposition<T1, T2, T3>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3>;

internal record SequentialComposition<T1, T2, T3, T4>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3, T4>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3, T4>;

internal record SequentialComposition<T1, T2, T3, T4, T5>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3, T4, T5>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3, T4, T5>;

internal record SequentialComposition<T1, T2, T3, T4, T5, T6>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3, T4, T5, T6>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3, T4, T5, T6>;

internal record SequentialComposition<T1, T2, T3, T4, T5, T6, T7>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3, T4, T5, T6, T7>;

internal record SequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7, T8>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8>;

internal record SequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7, T8, T9>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9>;

internal record SequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T1 CurrentComponent, IOption<ISequentialComposition<T2, T3, T4, T5, T6, T7, T8, T9, T10>> Next) : SequentialCompositionBase(CurrentComponent, Next), ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>;

public static class SequentialComposition
{
    public static ISequentialComposition<T1> Filled<T1>(T1 v1)
        where T1 : notnull =>
        (ISequentialComposition<T1>)CreateInternal([v1], []);

    public static ISequentialComposition<T1, T2> Filled<T1, T2>(T1 v1, T2 v2)
        where T1 : notnull
        where T2 : notnull =>
        (ISequentialComposition<T1, T2>)CreateInternal(
        [
            v1,
            v2,
        ], []);

    public static ISequentialComposition<T1, T2, T3> Filled<T1, T2, T3>(T1 v1, T2 v2, T3 v3)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull =>
        (ISequentialComposition<T1, T2, T3>)CreateInternal(
        [
            v1,
            v2,
            v3,
        ], []);

    public static ISequentialComposition<T1, T2, T3, T4> Filled<T1, T2, T3, T4>(T1 v1, T2 v2, T3 v3, T4 v4)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull =>
        (ISequentialComposition<T1, T2, T3, T4>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
        ], []);

    public static ISequentialComposition<T1, T2, T3, T4, T5> Filled<T1, T2, T3, T4, T5>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull =>
        (ISequentialComposition<T1, T2, T3, T4, T5>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
        ], []);

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6> Filled<T1, T2, T3, T4, T5, T6>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull =>
        (ISequentialComposition<T1, T2, T3, T4, T5, T6>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
            v6,
        ], []);

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7> Filled<T1, T2, T3, T4, T5, T6, T7>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull =>
        (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
            v6,
            v7,
        ], []);

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8> Filled<T1, T2, T3, T4, T5, T6, T7, T8>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull =>
        (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
            v6,
            v7,
            v8,
        ], []);

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9> Filled<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8, T9 v9)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull =>
        (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
            v6,
            v7,
            v8,
            v9,
        ], []);

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Filled<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8, T9 v9, T10 v10)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull
        where T10 : notnull =>
        (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
            v6,
            v7,
            v8,
            v9,
            v10,
        ], []);

    public static ISequentialComposition<T1, T2> WithEmpty<T1, T2>(this ISequentialComposition<T1> composition, Hint<T2> _)
    {
        var values = new List<object>(1);
        int emptyindex = 0;
        foreach (var opt in composition.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..composition.GetType().GetGenericArguments()[emptyindex..],
            typeof(T2),
        ];
        return (ISequentialComposition<T1, T2>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3> WithEmpty<T1, T2, T3>(this ISequentialComposition<T1, T2> data, Hint<T3> _)
    {
        var values = new List<object>(2);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T3),
        ];
        return (ISequentialComposition<T1, T2, T3>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3, T4> WithEmpty<T1, T2, T3, T4>(this ISequentialComposition<T1, T2, T3> data, Hint<T4> _)
    {
        var values = new List<object>(3);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T4),
        ];
        return (ISequentialComposition<T1, T2, T3, T4>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3, T4, T5> WithEmpty<T1, T2, T3, T4, T5>(this ISequentialComposition<T1, T2, T3, T4> data, Hint<T5> _)
    {
        var values = new List<object>(4);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T5),
        ];
        return (ISequentialComposition<T1, T2, T3, T4, T5>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6> WithEmpty<T1, T2, T3, T4, T5, T6>(this ISequentialComposition<T1, T2, T3, T4, T5> data, Hint<T6> _)
    {
        var values = new List<object>(5);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T6),
        ];
        return (ISequentialComposition<T1, T2, T3, T4, T5, T6>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7> WithEmpty<T1, T2, T3, T4, T5, T6, T7>(this ISequentialComposition<T1, T2, T3, T4, T5, T6> data, Hint<T7> _)
    {
        var values = new List<object>(6);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T7),
        ];
        return (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8> WithEmpty<T1, T2, T3, T4, T5, T6, T7, T8>(this ISequentialComposition<T1, T2, T3, T4, T5, T6, T7> data, Hint<T8> _)
    {
        var values = new List<object>(7);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T8),
        ];
        return (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9> WithEmpty<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8> data, Hint<T9> _)
    {
        var values = new List<object>(8);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T9),
        ];
        return (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> WithEmpty<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9> data, Hint<T10> _)
    {
        var values = new List<object>(9);
        int emptyindex = 0;
        foreach (var opt in data.Iterate())
        {
            if (!opt.Check(out object v)) break;
            values.Add(v);
            emptyindex++;
        }
        Type[] empties =
        [
            ..data.GetType().GetGenericArguments()[emptyindex..],
            typeof(T10),
        ];
        return (ISequentialComposition<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)CreateInternal(values.ToArray(), empties);
    }

    public static IEnumerable<IOption<object>> Iterate(this IIsSequentialComposition sequentialComposition)
    {
        bool remainingEmpty = false;
        yield return sequentialComposition.InternalCurrentComponent!.AsSome();
        while (sequentialComposition is not ISequentialCompositionFinalNode)
        {
            if (remainingEmpty || sequentialComposition.InternalNext.CheckNone(out sequentialComposition))
            {
                remainingEmpty = true;
                yield return new None<object>();
            }
            else { yield return sequentialComposition.InternalCurrentComponent!.AsSome(); }
        }
    }

    public static IEnumerable<IOption<object>> Iterate(this IOption<IIsSequentialComposition> sequentialCompositionOpt) => sequentialCompositionOpt.Check(out var sequentialComposition) ? Iterate(sequentialComposition) : [];

    private static IIsSequentialComposition CreateInternal(object[] values, Type[] empties)
    {
        Debug.Assert(values.Length > 0);
        Debug.Assert(values.Length + empties.Length <= 10);
        var sequenceTypes = values.Map(x => x.GetType()).Also(empties).ToArray();
        IIsSequentialComposition? seqData = null;
        for (int i = 0; i < values.Length; i++)
        {
            Debug.Assert(seqData is not null ^ (i == 0));
            int genericIndexCutoff = empties.Length + i + 1;
            var constructor = GetSeqDataConstructor(sequenceTypes[^genericIndexCutoff..]);
            object currentComponent = values[^(i + 1)];
            Lazy<Type> nextType = new(() => GetInterfaceType(sequenceTypes[^(genericIndexCutoff - 1)..]));
            seqData =
                (IIsSequentialComposition)
                (i == 0
                    ? empties.Length == 0
                        ? constructor.Invoke([currentComponent])
                        : constructor.Invoke(
                        [
                            currentComponent,
                            typeof(None<>).MakeGenericType(nextType.Value).GetConstructor([])!.Invoke([]),
                        ])
                    : constructor.Invoke(
                    [
                        currentComponent,
                        typeof(Some<>).MakeGenericType(nextType.Value).GetConstructor([nextType.Value])!.Invoke([seqData!]),
                    ]));
        }
        return seqData!;
    }

    private static ConstructorInfo GetSeqDataConstructor(Type[] sequenceTypes)
    {
        var constructionType = GetConcreteType(sequenceTypes);
        if (sequenceTypes.Length == 1) return constructionType.GetConstructor([sequenceTypes[0]])!;
        var nextType = typeof(IOption<>).MakeGenericType(GetInterfaceType(sequenceTypes[1..]));
        return constructionType.GetConstructor(
        [
            sequenceTypes[0],
            nextType,
        ])!;
    }

    private static Type GetConcreteType(Type[] sequenceTypes) =>
        (sequenceTypes.Length switch
        {
            1 => typeof(SequentialComposition<>),
            2 => typeof(SequentialComposition<,>),
            3 => typeof(SequentialComposition<,,>),
            4 => typeof(SequentialComposition<,,,>),
            5 => typeof(SequentialComposition<,,,,>),
            6 => typeof(SequentialComposition<,,,,,>),
            7 => typeof(SequentialComposition<,,,,,,>),
            8 => typeof(SequentialComposition<,,,,,,,>),
            9 => typeof(SequentialComposition<,,,,,,,,>),
            10 => typeof(SequentialComposition<,,,,,,,,,>),
            _ => throw new NotSupportedException(),
        }).MakeGenericType(sequenceTypes);

    private static Type GetInterfaceType(Type[] sequenceTypes) =>
        (sequenceTypes.Length switch
        {
            1 => typeof(ISequentialComposition<>),
            2 => typeof(ISequentialComposition<,>),
            3 => typeof(ISequentialComposition<,,>),
            4 => typeof(ISequentialComposition<,,,>),
            5 => typeof(ISequentialComposition<,,,,>),
            6 => typeof(ISequentialComposition<,,,,,>),
            7 => typeof(ISequentialComposition<,,,,,,>),
            8 => typeof(ISequentialComposition<,,,,,,,>),
            9 => typeof(ISequentialComposition<,,,,,,,,>),
            10 => typeof(ISequentialComposition<,,,,,,,,,>),
            _ => throw new NotSupportedException(),
        }).MakeGenericType(sequenceTypes);
}