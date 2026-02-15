namespace SixShaded.NotRust;

using System.Diagnostics;
using System.Reflection;

//DEV: this can probably be implemented way better.
// rn its full reliant on reflection.

public interface IIsSequentialData
{
    internal object? InternalValue { get; }
    internal IOption<IIsSequentialData>? InternalNext { get; }
}
public interface ISequentialDataFinalNode;

public interface ISequentialDataNode<out T> : IIsSequentialData
{
    public T Value { get; }
}


public interface ISequentialData<out T1> : ISequentialDataFinalNode, ISequentialDataNode<T1>;

public interface ISequentialData<out T1, out T2> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3, out T4> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3, T4>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3, out T4, out T5> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3, T4, T5>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3, out T4, out T5, out T6> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3, T4, T5, T6>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3, out T4, out T5, out T6, out T7> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3, T4, T5, T6, T7>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3, T4, T5, T6, T7, T8>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3, T4, T5, T6, T7, T8, T9>> Next { get; }
}

public interface ISequentialData<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9, out T10> : ISequentialDataNode<T1>
{
    public IOption<ISequentialData<T2, T3, T4, T5, T6, T7, T8, T9, T10>> Next { get; }
}

internal abstract record SequentialDataBase(object? InternalValue, IOption<IIsSequentialData>? InternalNext) : IIsSequentialData;
internal record SequentialData<T1>(T1 Value) : SequentialDataBase(Value, null), ISequentialData<T1>;

internal record SequentialData<T1, T2>(T1 Value, IOption<ISequentialData<T2>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2>;

internal record SequentialData<T1, T2, T3>(T1 Value, IOption<ISequentialData<T2, T3>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3>;

internal record SequentialData<T1, T2, T3, T4>(T1 Value, IOption<ISequentialData<T2, T3, T4>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3, T4>;

internal record SequentialData<T1, T2, T3, T4, T5>(T1 Value, IOption<ISequentialData<T2, T3, T4, T5>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3, T4, T5>;

internal record SequentialData<T1, T2, T3, T4, T5, T6>(T1 Value, IOption<ISequentialData<T2, T3, T4, T5, T6>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3, T4, T5, T6>;

internal record SequentialData<T1, T2, T3, T4, T5, T6, T7>(T1 Value, IOption<ISequentialData<T2, T3, T4, T5, T6, T7>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3, T4, T5, T6, T7>;

internal record SequentialData<T1, T2, T3, T4, T5, T6, T7, T8>(T1 Value, IOption<ISequentialData<T2, T3, T4, T5, T6, T7, T8>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8>;

internal record SequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T1 Value, IOption<ISequentialData<T2, T3, T4, T5, T6, T7, T8, T9>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9>;

internal record SequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T1 Value, IOption<ISequentialData<T2, T3, T4, T5, T6, T7, T8, T9, T10>> Next) : SequentialDataBase(Value, Next), ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>;

public static class SequentialData
{
    public static ISequentialData<T1> Filled<T1>(T1 v1)
        where T1 : notnull =>
        (ISequentialData<T1>)CreateInternal([v1], []);

    public static ISequentialData<T1, T2> Filled<T1, T2>(T1 v1, T2 v2)
        where T1 : notnull
        where T2 : notnull =>
        (ISequentialData<T1, T2>)CreateInternal(
        [
            v1,
            v2,
        ], []);

    public static ISequentialData<T1, T2, T3> Filled<T1, T2, T3>(T1 v1, T2 v2, T3 v3)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull =>
        (ISequentialData<T1, T2, T3>)CreateInternal(
        [
            v1,
            v2,
            v3,
        ], []);

    public static ISequentialData<T1, T2, T3, T4> Filled<T1, T2, T3, T4>(T1 v1, T2 v2, T3 v3, T4 v4)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull =>
        (ISequentialData<T1, T2, T3, T4>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
        ], []);

    public static ISequentialData<T1, T2, T3, T4, T5> Filled<T1, T2, T3, T4, T5>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull =>
        (ISequentialData<T1, T2, T3, T4, T5>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
        ], []);

    public static ISequentialData<T1, T2, T3, T4, T5, T6> Filled<T1, T2, T3, T4, T5, T6>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull =>
        (ISequentialData<T1, T2, T3, T4, T5, T6>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
            v6,
        ], []);

    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7> Filled<T1, T2, T3, T4, T5, T6, T7>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull =>
        (ISequentialData<T1, T2, T3, T4, T5, T6, T7>)CreateInternal(
        [
            v1,
            v2,
            v3,
            v4,
            v5,
            v6,
            v7,
        ], []);

    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8> Filled<T1, T2, T3, T4, T5, T6, T7, T8>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull =>
        (ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8>)CreateInternal(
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

    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9> Filled<T1, T2, T3, T4, T5, T6, T7, T8, T9>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8, T9 v9)
        where T1 : notnull
        where T2 : notnull
        where T3 : notnull
        where T4 : notnull
        where T5 : notnull
        where T6 : notnull
        where T7 : notnull
        where T8 : notnull
        where T9 : notnull =>
        (ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9>)CreateInternal(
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

    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Filled<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(T1 v1, T2 v2, T3 v3, T4 v4, T5 v5, T6 v6, T7 v7, T8 v8, T9 v9, T10 v10)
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
        (ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)CreateInternal(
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

    public static ISequentialData<T1, T2> WithEmpty<T1, T2>(this ISequentialData<T1> data, Hint<T2> _)
    {
        var values = new List<object>(1);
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
            typeof(T2),
        ];
        return (ISequentialData<T1, T2>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialData<T1, T2, T3> WithEmpty<T1, T2, T3>(this ISequentialData<T1, T2> data, Hint<T3> _)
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
        return (ISequentialData<T1, T2, T3>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialData<T1, T2, T3, T4> WithEmpty<T1, T2, T3, T4>(this ISequentialData<T1, T2, T3> data, Hint<T4> _)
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
        return (ISequentialData<T1, T2, T3, T4>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialData<T1, T2, T3, T4, T5> WithEmpty<T1, T2, T3, T4, T5>(this ISequentialData<T1, T2, T3, T4> data, Hint<T5> _)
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
        return (ISequentialData<T1, T2, T3, T4, T5>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialData<T1, T2, T3, T4, T5, T6> WithEmpty<T1, T2, T3, T4, T5, T6>(this ISequentialData<T1, T2, T3, T4, T5> data, Hint<T6> _)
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
        return (ISequentialData<T1, T2, T3, T4, T5, T6>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7> WithEmpty<T1, T2, T3, T4, T5, T6, T7>(this ISequentialData<T1, T2, T3, T4, T5, T6> data, Hint<T7> _)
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
        return (ISequentialData<T1, T2, T3, T4, T5, T6, T7>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8> WithEmpty<T1, T2, T3, T4, T5, T6, T7, T8>(this ISequentialData<T1, T2, T3, T4, T5, T6, T7> data, Hint<T8> _)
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
        return (ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8>)CreateInternal(values.ToArray(), empties);
    }

    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9> WithEmpty<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8> data, Hint<T9> _)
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
        return (ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9>)CreateInternal(values.ToArray(), empties);
    }
    public static ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> WithEmpty<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9> data, Hint<T10> _)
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
        return (ISequentialData<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>)CreateInternal(values.ToArray(), empties);
    }


    public static IEnumerable<IOption<object>> Iterate(this IIsSequentialData sequentialData)
    {
        bool remainingEmpty = false;
        yield return sequentialData.InternalValue!.AsSome();
        while (sequentialData is not ISequentialDataFinalNode)
        {
            if (remainingEmpty || (sequentialData.InternalNext.CheckNone(out sequentialData)))
            {
                remainingEmpty = true;
                yield return new None<object>();
            }
            else
            {
                yield return sequentialData.InternalValue!.AsSome();
            }
        }
    }

    public static IEnumerable<IOption<object>> Iterate(this IOption<IIsSequentialData> sequentialDataOpt) => sequentialDataOpt.Check(out var sequentialData) ? Iterate(sequentialData) : [];
    private static IIsSequentialData CreateInternal(object[] values, Type[] empties)
    {
        Debug.Assert(values.Length > 0);
        Debug.Assert(values.Length + empties.Length <= 10);
        var sequenceTypes = values.Map(x => x.GetType()).Also(empties).ToArray();
        IIsSequentialData? seqData = null;
        for (int i = 0; i < values.Length; i++)
        {
            Debug.Assert(seqData is not null ^ (i == 0));
            int genericIndexCutoff = empties.Length + i + 1;
            var constructor = GetSeqDataConstructor(sequenceTypes[^genericIndexCutoff..]);
            object currentValue = values[^(i + 1)];
            Lazy<Type> nextType = new(() => GetInterfaceType(sequenceTypes[^(genericIndexCutoff - 1)..]));
            seqData =
                (IIsSequentialData)
                (i == 0
                    ? empties.Length == 0
                        ? constructor.Invoke([currentValue])
                        : constructor.Invoke(
                        [
                            currentValue,
                            typeof(None<>).MakeGenericType(nextType.Value).GetConstructor([])!.Invoke([]),
                        ])
                    : constructor.Invoke(
                    [
                        currentValue,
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
            1 => typeof(SequentialData<>),
            2 => typeof(SequentialData<,>),
            3 => typeof(SequentialData<,,>),
            4 => typeof(SequentialData<,,,>),
            5 => typeof(SequentialData<,,,,>),
            6 => typeof(SequentialData<,,,,,>),
            7 => typeof(SequentialData<,,,,,,>),
            8 => typeof(SequentialData<,,,,,,,>),
            9 => typeof(SequentialData<,,,,,,,,>),
            10 => typeof(SequentialData<,,,,,,,,,>),
            _ => throw new NotSupportedException(),
        }).MakeGenericType(sequenceTypes);

    private static Type GetInterfaceType(Type[] sequenceTypes) =>
        (sequenceTypes.Length switch
        {
            1 => typeof(ISequentialData<>),
            2 => typeof(ISequentialData<,>),
            3 => typeof(ISequentialData<,,>),
            4 => typeof(ISequentialData<,,,>),
            5 => typeof(ISequentialData<,,,,>),
            6 => typeof(ISequentialData<,,,,,>),
            7 => typeof(ISequentialData<,,,,,,>),
            8 => typeof(ISequentialData<,,,,,,,>),
            9 => typeof(ISequentialData<,,,,,,,,>),
            10 => typeof(ISequentialData<,,,,,,,,,>),
            _ => throw new NotSupportedException(),
        }).MakeGenericType(sequenceTypes);
}