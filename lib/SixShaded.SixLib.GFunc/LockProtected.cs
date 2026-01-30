namespace SixShaded.SixLib.GFunc;

public class LockProtected<T>(T initialValue)
{
    private T _value = initialValue;
    private readonly ReaderWriterLockSlim _lock = new();
    public ReaderWriterLockSlim InternalLock => _lock;

    ~LockProtected()
    {
        _lock.Dispose();
    }
    public T Read()
    {
        _lock.EnterReadLock();
        try { return _value; }
        finally { _lock.ExitReadLock(); }
    }

    public void Write(T value)
    {
        _lock.EnterWriteLock();
        try { _value = value; }
        finally { _lock.ExitWriteLock(); }
    }
    public Task<T> ReadWaitAsync()
    {
        return Task.Run(Read);
    }
    public Task WriteWaitAsync(T value)
    {
        return Task.Run(() => Write(value));
    }
}