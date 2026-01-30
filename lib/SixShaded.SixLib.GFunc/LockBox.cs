namespace SixShaded.SixLib.GFunc;

public class LockBox<T>(T initialValue)
{
    private T _value = initialValue;
    private readonly ReaderWriterLockSlim _lock = new();
    public ReaderWriterLockSlim InternalLock => _lock;

    ~LockBox()
    {
        _lock.Dispose();
    }
    public T GetBlocking()
    {
        _lock.EnterReadLock();
        try { return _value; }
        finally { _lock.ExitReadLock(); }
    }

    public void SetBlocking(T value)
    {
        _lock.EnterWriteLock();
        try { _value = value; }
        finally { _lock.ExitWriteLock(); }
    }
    public Task<T> GetAsync()
    {
        return Task.Run(GetBlocking);
    }
    public Task SetAsync(T value)
    {
        return Task.Run(() => SetBlocking(value));
    }
}