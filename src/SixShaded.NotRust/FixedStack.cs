namespace SixShaded.NotRust;

public interface IFixedStackNode<out T>
{
    public T Value { get; }
}

#region IFixedStack

public interface IFixedStack<out T1>
    : IFixedStackNode<T1>, IFixedEventualStack<T1>
{ }

public interface IFixedStack<out T1, out T2>
    : IFixedStackNode<T2>, IFixedEventualStack<T1, T2>
{
    public IFixedStack<T1> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3>
    : IFixedStackNode<T3>, IFixedEventualStack<T1, T2, T3>
{
    public IFixedStack<T1, T2> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3, out T4>
    : IFixedStackNode<T4>, IFixedEventualStack<T1, T2, T3, T4>
{
    public IFixedStack<T1, T2, T3> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3, out T4, out T5>
    : IFixedStackNode<T5>, IFixedEventualStack<T1, T2, T3, T4, T5>
{
    public IFixedStack<T1, T2, T3, T4> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3, out T4, out T5, out T6>
    : IFixedStackNode<T6>, IFixedEventualStack<T1, T2, T3, T4, T5, T6>
{
    public IFixedStack<T1, T2, T3, T4, T5> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7>
    : IFixedStackNode<T7>, IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7>
{
    public IFixedStack<T1, T2, T3, T4, T5, T6> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8>
    : IFixedStackNode<T8>, IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8>
{
    public IFixedStack<T1, T2, T3, T4, T5, T6, T7> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9>
    : IFixedStackNode<T9>, IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
    public IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8> Next { get; }
}

public interface IFixedStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9, out T10>
    : IFixedStackNode<T10>, IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
{
    public IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> Next { get; }
}

#endregion

#region IFixedEventualStack

public interface IFixedEventualStack<out T1>
{ }

public interface IFixedEventualStack<out T1, out T2>
{
    public IFixedEventualStack<T1> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3>
{
    public IFixedEventualStack<T1, T2> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3, out T4>
{
    public IFixedEventualStack<T1, T2, T3> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3, out T4, out T5>
{
    public IFixedEventualStack<T1, T2, T3, T4> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3, out T4, out T5, out T6>
{
    public IFixedEventualStack<T1, T2, T3, T4, T5> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7>
{
    public IFixedEventualStack<T1, T2, T3, T4, T5, T6> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8>
{
    public IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9>
{
    public IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> Next { get; }
}

public interface IFixedEventualStack<out T1, out T2, out T3, out T4, out T5, out T6, out T7, out T8, out T9, out T10>
{
    public IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> Next { get; }
}

#endregion

#region FixedStack

public sealed record FixedStack<T1>
    : IFixedStack<T1>
{
    public required T1 Value { get; init; }
}

public sealed record FixedStack<T1, T2>
    : IFixedStack<T1, T2>
{
    public required IFixedStack<T1> Next { get; init; }
    public required T2 Value { get; init; }
    IFixedEventualStack<T1> IFixedEventualStack<T1, T2>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3>
    : IFixedStack<T1, T2, T3>
{
    public required IFixedStack<T1, T2> Next { get; init; }
    public required T3 Value { get; init; }
    IFixedEventualStack<T1, T2> IFixedEventualStack<T1, T2, T3>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3, T4>
    : IFixedStack<T1, T2, T3, T4>
{
    public required IFixedStack<T1, T2, T3> Next { get; init; }
    public required T4 Value { get; init; }
    IFixedEventualStack<T1, T2, T3> IFixedEventualStack<T1, T2, T3, T4>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3, T4, T5>
    : IFixedStack<T1, T2, T3, T4, T5>
{
    public required IFixedStack<T1, T2, T3, T4> Next { get; init; }
    public required T5 Value { get; init; }
    IFixedEventualStack<T1, T2, T3, T4> IFixedEventualStack<T1, T2, T3, T4, T5>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3, T4, T5, T6>
    : IFixedStack<T1, T2, T3, T4, T5, T6>
{
    public required IFixedStack<T1, T2, T3, T4, T5> Next { get; init; }
    public required T6 Value { get; init; }
    IFixedEventualStack<T1, T2, T3, T4, T5> IFixedEventualStack<T1, T2, T3, T4, T5, T6>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3, T4, T5, T6, T7>
    : IFixedStack<T1, T2, T3, T4, T5, T6, T7>
{
    public required IFixedStack<T1, T2, T3, T4, T5, T6> Next { get; init; }
    public required T7 Value { get; init; }
    IFixedEventualStack<T1, T2, T3, T4, T5, T6> IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3, T4, T5, T6, T7, T8>
    : IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>
{
    public required IFixedStack<T1, T2, T3, T4, T5, T6, T7> Next { get; init; }
    public required T8 Value { get; init; }
    IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>
    : IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
    public required IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8> Next { get; init; }
    public required T9 Value { get; init; }
    IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>.Next => Next;
}

public sealed record FixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
    : IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
{
    public required IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> Next { get; init; }
    public required T10 Value { get; init; }
    IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>.Next => Next;
}

#endregion

#region FixedEventualStack

public sealed record FixedEventualStack<T1>
    : IFixedEventualStack<T1>;

public sealed record FixedEventualStack<T1, T2>
    : IFixedEventualStack<T1, T2>
{
    public required IFixedEventualStack<T1> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3>
    : IFixedEventualStack<T1, T2, T3>
{
    public required IFixedEventualStack<T1, T2> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3, T4>
    : IFixedEventualStack<T1, T2, T3, T4>
{
    public required IFixedEventualStack<T1, T2, T3> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3, T4, T5>
    : IFixedEventualStack<T1, T2, T3, T4, T5>
{
    public required IFixedEventualStack<T1, T2, T3, T4> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3, T4, T5, T6>
    : IFixedEventualStack<T1, T2, T3, T4, T5, T6>
{
    public required IFixedEventualStack<T1, T2, T3, T4, T5> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3, T4, T5, T6, T7>
    : IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7>
{
    public required IFixedEventualStack<T1, T2, T3, T4, T5, T6> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8>
    : IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8>
{
    public required IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>
    : IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
    public required IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> Next { get; init; }
}

public sealed record FixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
    : IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
{
    public required IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> Next { get; init; }
}

#endregion

public static class FixedStack
{
    public static IFixedEventualStack<T1> Start<T1>() => new FixedEventualStack<T1>();

    public static IFixedStack<T1> Start<T1>(T1 value) =>
        new FixedStack<T1>
        {
            Value = value,
        };

    #region Eventually

    public static IFixedEventualStack<T1, T2> Eventually<T1, T2>(this IFixedEventualStack<T1> stack, T2 value) =>
        new FixedEventualStack<T1, T2>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3> Eventually<T1, T2, T3>(this IFixedEventualStack<T1, T2> stack, T3 value) =>
        new FixedEventualStack<T1, T2, T3>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3, T4> Eventually<T1, T2, T3, T4>(this IFixedEventualStack<T1, T2, T3> stack, T4 value) =>
        new FixedEventualStack<T1, T2, T3, T4>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3, T4, T5> Eventually<T1, T2, T3, T4, T5>(this IFixedEventualStack<T1, T2, T3, T4> stack, T5 value) =>
        new FixedEventualStack<T1, T2, T3, T4, T5>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3, T4, T5, T6> Eventually<T1, T2, T3, T4, T5, T6>(this IFixedEventualStack<T1, T2, T3, T4, T5> stack, T6 value) =>
        new FixedEventualStack<T1, T2, T3, T4, T5, T6>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> Eventually<T1, T2, T3, T4, T5, T6, T7>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6> stack, T7 value) =>
        new FixedEventualStack<T1, T2, T3, T4, T5, T6, T7>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> Eventually<T1, T2, T3, T4, T5, T6, T7, T8>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> stack, T8 value) =>
        new FixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> Eventually<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> stack, T9 value) =>
        new FixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>
        {
            Next = stack,
        };

    public static IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Eventually<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> stack, T10 value) =>
        new FixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
        {
            Next = stack,
        };

    #endregion

    #region FindTopAndSwitch

    public static IOption<TResult> FindTopAndSwitch<TResult, T1>
    (
        this IFixedEventualStack<T1> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s1)) return new None<TResult>();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1>
    (
        this IFixedEventualStack<T1> stack,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s1)) return false;
        f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2>
    (
        this IFixedEventualStack<T1, T2> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s2)) return new None<TResult>();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2>
    (
        this IFixedEventualStack<T1, T2> stack,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s2)) return false;
        if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3>
    (
        this IFixedEventualStack<T1, T2, T3> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s3)) return new None<TResult>();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3>
    (
        this IFixedEventualStack<T1, T2, T3> stack,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s3)) return false;
        if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3, T4>
    (
        this IFixedEventualStack<T1, T2, T3, T4> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3, T4>, TResult> f4,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s4)) return new None<TResult>();
        if (s4.Next.Observe().CheckNone(out var s3)) return f4(s4).AsSome();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3, T4>
    (
        this IFixedEventualStack<T1, T2, T3, T4> stack,
        Action<IFixedStack<T1, T2, T3, T4>> f4,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s4)) return false;
        if (s4.Next.Observe().CheckNone(out var s3)) f4(s4);
        else if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3, T4, T5>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3, T4, T5>, TResult> f5,
        Func<IFixedStack<T1, T2, T3, T4>, TResult> f4,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s5)) return new None<TResult>();
        if (s5.Next.Observe().CheckNone(out var s4)) return f5(s5).AsSome();
        if (s4.Next.Observe().CheckNone(out var s3)) return f4(s4).AsSome();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3, T4, T5>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5> stack,
        Action<IFixedStack<T1, T2, T3, T4, T5>> f5,
        Action<IFixedStack<T1, T2, T3, T4>> f4,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s5)) return false;
        if (s5.Next.Observe().CheckNone(out var s4)) f5(s5);
        else if (s4.Next.Observe().CheckNone(out var s3)) f4(s4);
        else if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3, T4, T5, T6>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6>, TResult> f6,
        Func<IFixedStack<T1, T2, T3, T4, T5>, TResult> f5,
        Func<IFixedStack<T1, T2, T3, T4>, TResult> f4,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s6)) return new None<TResult>();
        if (s6.Next.Observe().CheckNone(out var s5)) return f6(s6).AsSome();
        if (s5.Next.Observe().CheckNone(out var s4)) return f5(s5).AsSome();
        if (s4.Next.Observe().CheckNone(out var s3)) return f4(s4).AsSome();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3, T4, T5, T6>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6> stack,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6>> f6,
        Action<IFixedStack<T1, T2, T3, T4, T5>> f5,
        Action<IFixedStack<T1, T2, T3, T4>> f4,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s6)) return false;
        if (s6.Next.Observe().CheckNone(out var s5)) f6(s6);
        else if (s5.Next.Observe().CheckNone(out var s4)) f5(s5);
        else if (s4.Next.Observe().CheckNone(out var s3)) f4(s4);
        else if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3, T4, T5, T6, T7>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7>, TResult> f7,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6>, TResult> f6,
        Func<IFixedStack<T1, T2, T3, T4, T5>, TResult> f5,
        Func<IFixedStack<T1, T2, T3, T4>, TResult> f4,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s7)) return new None<TResult>();
        if (s7.Next.Observe().CheckNone(out var s6)) return f7(s7).AsSome();
        if (s6.Next.Observe().CheckNone(out var s5)) return f6(s6).AsSome();
        if (s5.Next.Observe().CheckNone(out var s4)) return f5(s5).AsSome();
        if (s4.Next.Observe().CheckNone(out var s3)) return f4(s4).AsSome();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3, T4, T5, T6, T7>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> stack,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7>> f7,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6>> f6,
        Action<IFixedStack<T1, T2, T3, T4, T5>> f5,
        Action<IFixedStack<T1, T2, T3, T4>> f4,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s7)) return false;
        if (s7.Next.Observe().CheckNone(out var s6)) f7(s7);
        else if (s6.Next.Observe().CheckNone(out var s5)) f6(s6);
        else if (s5.Next.Observe().CheckNone(out var s4)) f5(s5);
        else if (s4.Next.Observe().CheckNone(out var s3)) f4(s4);
        else if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3, T4, T5, T6, T7, T8>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>, TResult> f8,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7>, TResult> f7,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6>, TResult> f6,
        Func<IFixedStack<T1, T2, T3, T4, T5>, TResult> f5,
        Func<IFixedStack<T1, T2, T3, T4>, TResult> f4,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s8)) return new None<TResult>();
        if (s8.Next.Observe().CheckNone(out var s7)) return f8(s8).AsSome();
        if (s7.Next.Observe().CheckNone(out var s6)) return f7(s7).AsSome();
        if (s6.Next.Observe().CheckNone(out var s5)) return f6(s6).AsSome();
        if (s5.Next.Observe().CheckNone(out var s4)) return f5(s5).AsSome();
        if (s4.Next.Observe().CheckNone(out var s3)) return f4(s4).AsSome();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3, T4, T5, T6, T7, T8>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> stack,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>> f8,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7>> f7,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6>> f6,
        Action<IFixedStack<T1, T2, T3, T4, T5>> f5,
        Action<IFixedStack<T1, T2, T3, T4>> f4,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s8)) return false;
        if (s8.Next.Observe().CheckNone(out var s7)) f8(s8);
        else if (s7.Next.Observe().CheckNone(out var s6)) f7(s7);
        else if (s6.Next.Observe().CheckNone(out var s5)) f6(s6);
        else if (s5.Next.Observe().CheckNone(out var s4)) f5(s5);
        else if (s4.Next.Observe().CheckNone(out var s3)) f4(s4);
        else if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3, T4, T5, T6, T7, T8, T9>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>, TResult> f9,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>, TResult> f8,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7>, TResult> f7,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6>, TResult> f6,
        Func<IFixedStack<T1, T2, T3, T4, T5>, TResult> f5,
        Func<IFixedStack<T1, T2, T3, T4>, TResult> f4,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s9)) return new None<TResult>();
        if (s9.Next.Observe().CheckNone(out var s8)) return f9(s9).AsSome();
        if (s8.Next.Observe().CheckNone(out var s7)) return f8(s8).AsSome();
        if (s7.Next.Observe().CheckNone(out var s6)) return f7(s7).AsSome();
        if (s6.Next.Observe().CheckNone(out var s5)) return f6(s6).AsSome();
        if (s5.Next.Observe().CheckNone(out var s4)) return f5(s5).AsSome();
        if (s4.Next.Observe().CheckNone(out var s3)) return f4(s4).AsSome();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3, T4, T5, T6, T7, T8, T9>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> stack,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>> f9,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>> f8,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7>> f7,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6>> f6,
        Action<IFixedStack<T1, T2, T3, T4, T5>> f5,
        Action<IFixedStack<T1, T2, T3, T4>> f4,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s9)) return false;
        if (s9.Next.Observe().CheckNone(out var s8)) f9(s9);
        else if (s8.Next.Observe().CheckNone(out var s7)) f8(s8);
        else if (s7.Next.Observe().CheckNone(out var s6)) f7(s7);
        else if (s6.Next.Observe().CheckNone(out var s5)) f6(s6);
        else if (s5.Next.Observe().CheckNone(out var s4)) f5(s5);
        else if (s4.Next.Observe().CheckNone(out var s3)) f4(s4);
        else if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    public static IOption<TResult> FindTopAndSwitch<TResult, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> stack,
        Hint<TResult> _,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>, TResult> f10,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>, TResult> f9,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>, TResult> f8,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6, T7>, TResult> f7,
        Func<IFixedStack<T1, T2, T3, T4, T5, T6>, TResult> f6,
        Func<IFixedStack<T1, T2, T3, T4, T5>, TResult> f5,
        Func<IFixedStack<T1, T2, T3, T4>, TResult> f4,
        Func<IFixedStack<T1, T2, T3>, TResult> f3,
        Func<IFixedStack<T1, T2>, TResult> f2,
        Func<IFixedStack<T1>, TResult> f1
    )
    {
        if (stack.Observe().CheckNone(out var s10)) return new None<TResult>();
        if (s10.Next.Observe().CheckNone(out var s9)) return f10(s10).AsSome();
        if (s9.Next.Observe().CheckNone(out var s8)) return f9(s9).AsSome();
        if (s8.Next.Observe().CheckNone(out var s7)) return f8(s8).AsSome();
        if (s7.Next.Observe().CheckNone(out var s6)) return f7(s7).AsSome();
        if (s6.Next.Observe().CheckNone(out var s5)) return f6(s6).AsSome();
        if (s5.Next.Observe().CheckNone(out var s4)) return f5(s5).AsSome();
        if (s4.Next.Observe().CheckNone(out var s3)) return f4(s4).AsSome();
        if (s3.Next.Observe().CheckNone(out var s2)) return f3(s3).AsSome();
        if (s2.Next.Observe().CheckNone(out var s1)) return f2(s2).AsSome();
        return f1(s1.Value).AsSome();
    }

    public static bool FindTopAndSwitch<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
    (
        this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> stack,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>> f10,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>> f9,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>> f8,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6, T7>> f7,
        Action<IFixedStack<T1, T2, T3, T4, T5, T6>> f6,
        Action<IFixedStack<T1, T2, T3, T4, T5>> f5,
        Action<IFixedStack<T1, T2, T3, T4>> f4,
        Action<IFixedStack<T1, T2, T3>> f3,
        Action<IFixedStack<T1, T2>> f2,
        Action<IFixedStack<T1>> f1
    )
    {
        if (stack.Observe().CheckNone(out var s10)) return false;
        if (s10.Next.Observe().CheckNone(out var s9)) f10(s10);
        else if (s9.Next.Observe().CheckNone(out var s8)) f9(s9);
        else if (s8.Next.Observe().CheckNone(out var s7)) f8(s8);
        else if (s7.Next.Observe().CheckNone(out var s6)) f7(s7);
        else if (s6.Next.Observe().CheckNone(out var s5)) f6(s6);
        else if (s5.Next.Observe().CheckNone(out var s4)) f5(s5);
        else if (s4.Next.Observe().CheckNone(out var s3)) f4(s4);
        else if (s3.Next.Observe().CheckNone(out var s2)) f3(s3);
        else if (s2.Next.Observe().CheckNone(out var s1)) f2(s2);
        else f1(s1);
        return true;
    }

    #endregion

    #region Horizontalize

    public static IFixedStack<T1> Horizontalize<T1>(this IFixedStack<T1> stack, out T1 v1)
    {
        v1 = stack.Value;
        return stack;
    }

    public static IFixedStack<T1, T2> Horizontalize<T1, T2>(this IFixedStack<T1, T2> stack, out T2 v2, out T1 v1)
    {
        var s1 = stack.Next;
        v2 = stack.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3> Horizontalize<T1, T2, T3>(this IFixedStack<T1, T2, T3> stack, out T3 v3, out T2 v2, out T1 v1)
    {
        var s2 = stack.Next;
        var s1 = s2.Next;
        v3 = stack.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3, T4> Horizontalize<T1, T2, T3, T4>(this IFixedStack<T1, T2, T3, T4> stack, out T4 v4, out T3 v3, out T2 v2, out T1 v1)
    {
        var s3 = stack.Next;
        var s2 = s3.Next;
        var s1 = s2.Next;
        v4 = stack.Value;
        v3 = s3.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3, T4, T5> Horizontalize<T1, T2, T3, T4, T5>(this IFixedStack<T1, T2, T3, T4, T5> stack, out T5 v5, out T4 v4, out T3 v3, out T2 v2, out T1 v1)
    {
        var s4 = stack.Next;
        var s3 = s4.Next;
        var s2 = s3.Next;
        var s1 = s2.Next;
        v5 = stack.Value;
        v4 = s4.Value;
        v3 = s3.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3, T4, T5, T6> Horizontalize<T1, T2, T3, T4, T5, T6>(this IFixedStack<T1, T2, T3, T4, T5, T6> stack, out T6 v6, out T5 v5, out T4 v4, out T3 v3, out T2 v2, out T1 v1)
    {
        var s5 = stack.Next;
        var s4 = s5.Next;
        var s3 = s4.Next;
        var s2 = s3.Next;
        var s1 = s2.Next;
        v6 = stack.Value;
        v5 = s5.Value;
        v4 = s4.Value;
        v3 = s3.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7> Horizontalize<T1, T2, T3, T4, T5, T6, T7>(this IFixedStack<T1, T2, T3, T4, T5, T6, T7> stack, out T7 v7, out T6 v6, out T5 v5, out T4 v4, out T3 v3, out T2 v2, out T1 v1)
    {
        var s6 = stack.Next;
        var s5 = s6.Next;
        var s4 = s5.Next;
        var s3 = s4.Next;
        var s2 = s3.Next;
        var s1 = s2.Next;
        v7 = stack.Value;
        v6 = s6.Value;
        v5 = s5.Value;
        v4 = s4.Value;
        v3 = s3.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8> Horizontalize<T1, T2, T3, T4, T5, T6, T7, T8>(this IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8> stack, out T8 v8, out T7 v7, out T6 v6, out T5 v5, out T4 v4, out T3 v3, out T2 v2, out T1 v1)
    {
        var s7 = stack.Next;
        var s6 = s7.Next;
        var s5 = s6.Next;
        var s4 = s5.Next;
        var s3 = s4.Next;
        var s2 = s3.Next;
        var s1 = s2.Next;
        v8 = stack.Value;
        v7 = s7.Value;
        v6 = s6.Value;
        v5 = s5.Value;
        v4 = s4.Value;
        v3 = s3.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> Horizontalize<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> stack, out T9 v9, out T8 v8, out T7 v7, out T6 v6, out T5 v5, out T4 v4, out T3 v3, out T2 v2, out T1 v1)
    {
        var s8 = stack.Next;
        var s7 = s8.Next;
        var s6 = s7.Next;
        var s5 = s6.Next;
        var s4 = s5.Next;
        var s3 = s4.Next;
        var s2 = s3.Next;
        var s1 = s2.Next;
        v9 = stack.Value;
        v8 = s8.Value;
        v7 = s7.Value;
        v6 = s6.Value;
        v5 = s5.Value;
        v4 = s4.Value;
        v3 = s3.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Horizontalize<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> stack, out T10 v10, out T9 v9, out T8 v8, out T7 v7, out T6 v6, out T5 v5, out T4 v4, out T3 v3, out T2 v2, out T1 v1)
    {
        var s9 = stack.Next;
        var s8 = s9.Next;
        var s7 = s8.Next;
        var s6 = s7.Next;
        var s5 = s6.Next;
        var s4 = s5.Next;
        var s3 = s4.Next;
        var s2 = s3.Next;
        var s1 = s2.Next;
        v10 = stack.Value;
        v9 = s9.Value;
        v8 = s8.Value;
        v7 = s7.Value;
        v6 = s6.Value;
        v5 = s5.Value;
        v4 = s4.Value;
        v3 = s3.Value;
        v2 = s2.Value;
        v1 = s1.Value;
        return stack;
    }

    #endregion

    #region Observe

    public static IOption<IFixedStack<T1>> Observe<T1>(this IFixedEventualStack<T1> stack) => stack is IFixedStack<T1> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1>>();
    public static IOption<IFixedStack<T1, T2>> Observe<T1, T2>(this IFixedEventualStack<T1, T2> stack) => stack is IFixedStack<T1, T2> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2>>();
    public static IOption<IFixedStack<T1, T2, T3>> Observe<T1, T2, T3>(this IFixedEventualStack<T1, T2, T3> stack) => stack is IFixedStack<T1, T2, T3> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3>>();
    public static IOption<IFixedStack<T1, T2, T3, T4>> Observe<T1, T2, T3, T4>(this IFixedEventualStack<T1, T2, T3, T4> stack) => stack is IFixedStack<T1, T2, T3, T4> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3, T4>>();
    public static IOption<IFixedStack<T1, T2, T3, T4, T5>> Observe<T1, T2, T3, T4, T5>(this IFixedEventualStack<T1, T2, T3, T4, T5> stack) => stack is IFixedStack<T1, T2, T3, T4, T5> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3, T4, T5>>();
    public static IOption<IFixedStack<T1, T2, T3, T4, T5, T6>> Observe<T1, T2, T3, T4, T5, T6>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6> stack) => stack is IFixedStack<T1, T2, T3, T4, T5, T6> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3, T4, T5, T6>>();
    public static IOption<IFixedStack<T1, T2, T3, T4, T5, T6, T7>> Observe<T1, T2, T3, T4, T5, T6, T7>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7> stack) => stack is IFixedStack<T1, T2, T3, T4, T5, T6, T7> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3, T4, T5, T6, T7>>();
    public static IOption<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>> Observe<T1, T2, T3, T4, T5, T6, T7, T8>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8> stack) => stack is IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8>>();
    public static IOption<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>> Observe<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> stack) => stack is IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>>();
    public static IOption<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>> Observe<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this IFixedEventualStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> stack) => stack is IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> fixedStack ? fixedStack.AsSome() : new None<IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>>();

    #endregion

    #region Push

    public static IFixedStack<T1, T2> Push<T1, T2>(this IFixedStack<T1> stack, T2 value) =>
        new FixedStack<T1, T2>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3> Push<T1, T2, T3>(this IFixedStack<T1, T2> stack, T3 value) =>
        new FixedStack<T1, T2, T3>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3, T4> Push<T1, T2, T3, T4>(this IFixedStack<T1, T2, T3> stack, T4 value) =>
        new FixedStack<T1, T2, T3, T4>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3, T4, T5> Push<T1, T2, T3, T4, T5>(this IFixedStack<T1, T2, T3, T4> stack, T5 value) =>
        new FixedStack<T1, T2, T3, T4, T5>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3, T4, T5, T6> Push<T1, T2, T3, T4, T5, T6>(this IFixedStack<T1, T2, T3, T4, T5> stack, T6 value) =>
        new FixedStack<T1, T2, T3, T4, T5, T6>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7> Push<T1, T2, T3, T4, T5, T6, T7>(this IFixedStack<T1, T2, T3, T4, T5, T6> stack, T7 value) =>
        new FixedStack<T1, T2, T3, T4, T5, T6, T7>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8> Push<T1, T2, T3, T4, T5, T6, T7, T8>(this IFixedStack<T1, T2, T3, T4, T5, T6, T7> stack, T8 value) =>
        new FixedStack<T1, T2, T3, T4, T5, T6, T7, T8>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> Push<T1, T2, T3, T4, T5, T6, T7, T8, T9>(this IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8> stack, T9 value) =>
        new FixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9>
        {
            Next = stack,
            Value = value,
        };

    public static IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10> Push<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(this IFixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9> stack, T10 value) =>
        new FixedStack<T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>
        {
            Next = stack,
            Value = value,
        };

    #endregion
}