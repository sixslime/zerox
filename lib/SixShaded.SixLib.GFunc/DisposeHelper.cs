namespace SixShaded.SixLib.GFunc;

public class DisposeHelper(object owner)
{
    private readonly object _owner = owner;
    private bool _disposed = false;
    public Action? OnDispose { private get; init; }
    public Func<Task>? OnDisposeAsync { private get; init; }

    public class DisposeLock(DisposeHelper parent) : IDisposable, IAsyncDisposable
    {
        private DisposeHelper _parent = parent;
    }
}