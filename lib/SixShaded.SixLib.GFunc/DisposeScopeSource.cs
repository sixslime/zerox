namespace SixShaded.SixLib.GFunc;

public sealed class DisposeScopeSource
{
    private readonly object _owner;
    private bool _disposed;
    private readonly ScopeLock _scopeLock;
    private readonly ReaderWriterLockSlim _lock;
    public DisposeScopeSource(object owner)
    {
        _lock = new();
        _scopeLock = new(this);
        _owner = owner;
        _disposed = false;
    }

    /// <summary>
    /// Use <see cref="SetDisposed"/> if checking within owner's Dispose() method.
    /// </summary>
    public bool IsDisposed
    {
        get
        {
            try
            {
                _lock.EnterReadLock();
                return _disposed;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }
    public ScopeLock Scope
    {
        get
        {
            _lock.EnterReadLock();
            ObjectDisposedException.ThrowIf(_disposed, _owner);
            return _scopeLock;
        }
    }

    public sealed class ScopeLock : IDisposable
    {
        internal ScopeLock(DisposeScopeSource source)
        {
            _source = source;
        }
        private readonly DisposeScopeSource _source;

        public void Dispose() => _source._lock.ExitReadLock();
    }

    /// <summary>
    /// Should be at the top of owner's Dispose() method.
    /// </summary>
    /// <returns>
    /// false if already disposed.
    /// </returns>
    public bool SetDisposed()
    {
        try
        {
            _lock.EnterUpgradeableReadLock();
            if (_disposed) return false;
            _lock.EnterWriteLock();
            _disposed = true;
            _lock.ExitWriteLock();
            return true;
        }
        finally
        {
            _lock.ExitUpgradeableReadLock();
        }
    }
}