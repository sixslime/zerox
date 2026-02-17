namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
internal class LogicalServer : IDisposable
{
    private static Exception _disposedException => new ObjectDisposedException("LogicalServer");
    private DisposableResources? __disposableResources;
    private DisposableResources _resources => __disposableResources ?? throw _disposedException;
    public bool IsRunning => __disposableResources is not null;
    private class DisposableResources(ServerStartArgs args) : IDisposable
    {
        public TimerManager Timers { get; } = new();
        public FZORunner FZORunner { get; } // TODO
        public Channel<Func<Task>> SyncChannel { get; } =
            Channel.CreateUnbounded<Func<Task>>(
            new()
            {
                AllowSynchronousContinuations = true,
                SingleReader = true,
                SingleWriter = false,
            });

        public void Dispose()
        {
            var syncCompletion = new TaskCompletionSource();
            if (!SyncChannel.Writer.TryWrite(
                async () =>
                {
                    await DisposeInternal();
                    syncCompletion.SetResult();
                }))
                throw new("this should never fail to write.");
            // wait blocking for this action to be executed:
            syncCompletion.Task.Wait();
        }

        private async Task DisposeInternal()
        {
            _ = Timers.CancelAllTimers();
            SyncChannel.Writer.Complete();
        }
    }
    private LogicalServer(ServerStartArgs startArgs)
    {
        __disposableResources = new(startArgs);
    }

    public static LogicalServer StartNew(ServerStartArgs args)
    {
        // TODO: validate args
        return new(args);
    }

    public async Task SyncedExecutor()
    {
        var reader = _resources.SyncChannel.Reader;
        await foreach (var action in reader.ReadAllAsync().ConfigureAwait(false))
        {
            await action();
        }
    }
    public Guid ConnectClient(IClientBehavior client)
    {
        if (!IsRunning) throw _disposedException;
        throw new NotImplementedException();
    }

    public bool DisconnectClient(Guid clientId)
    {
        if (!IsRunning) throw _disposedException;
        throw new NotImplementedException();
    }
    public void Dispose()
    {
        _resources.Dispose();
        __disposableResources = null;
    }
}
