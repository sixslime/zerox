namespace SixShaded.SixLib.GFunc;
using System.Threading.Channels;
public class SyncedExecutor : IDisposable, IAsyncDisposable
{
    private readonly DisposeScopeSource _disposeScope;
    private readonly Channel<Action> _channel;
    private readonly TaskCompletionSource _completion;
    private bool _ignoreActions;
    private readonly Channel<Exception> _exceptionChannel;
    public ChannelReader<Exception> ExceptionReader => _exceptionChannel.Reader;
    public SyncedExecutor()
    {
        _disposeScope = new(this);
        _channel = Channel.CreateUnbounded<Action>(
        new()
        {
            AllowSynchronousContinuations = true,
            SingleWriter = false,
            SingleReader = true,
        });
        _exceptionChannel =
            Channel.CreateUnbounded<Exception>(
            new()
            {
                AllowSynchronousContinuations = true,
                SingleWriter = true,
                SingleReader = false,
            });
        _completion = new();
        _ignoreActions = false;
        Task.Run(ExecutionLoop);
    }

    private async Task ExecutionLoop()
    {
        try
        {
            await foreach (var action in _channel.Reader.ReadAllAsync())
            {
                if (_ignoreActions) break;
                try { action(); }
                catch (Exception ex) { await _exceptionChannel.Writer.WriteAsync(ex); }
            }
        }
        finally
        {
            _completion.SetResult();
        }
    }
    public void Queue(Action action)
    {
        using (_disposeScope.Scope)
        {
            _channel.Writer.TryWrite(action);
        }
    }

    public async Task<T> WaitFor<T>(Func<T> action)
    {
        var completion = new TaskCompletionSource<T>();
        Queue(
        () =>
        {
            completion.SetResult(action());
        });
        return await completion.Task;
    }
    public async Task WaitFor(Action action)
    {
        var completion = new TaskCompletionSource();
        Queue(
        () =>
        {
            action();
            completion.SetResult();
        });
        await completion.Task;
    }
    /// <summary>
    /// Sets disposed and immediately cancels/ignores all unexecuted actions.
    /// </summary>
    public void Dispose()
    {
        if (!_disposeScope.SetDisposed()) return;
        _ignoreActions = true;
        _channel.Writer.Complete();
        _exceptionChannel.Writer.Complete();
    }

    /// <summary>
    /// Sets disposed and waits for all actions to complete.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (!_disposeScope.SetDisposed()) return;
        _channel.Writer.Complete();
        await _completion.Task;
        _exceptionChannel.Writer.Complete();
    }
}