namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
using Shared.MessageData;
using Shared.Messages;

internal partial class LogicalServer : IDisposable
{

    private DisposableResources? __disposableResources;

    private LogicalServer(ServerStartArgs startArgs)
    {
        __disposableResources = new(startArgs);
        RunningTask = SyncedExecutor();
    }

    private static Exception _disposedException => new ObjectDisposedException("LogicalServer");
    private DisposableResources _resources => __disposableResources ?? throw _disposedException;
    public bool IsRunning => __disposableResources is not null;
    public Task RunningTask { get; }

    private void QueueSynced(Func<Task> action) => _resources.SyncChannel.Writer.TryWrite(action);
    private void QueueSynced(Action action) =>
        QueueSynced(
        () =>
        {
            action();
            return Task.CompletedTask;
        });
    private async Task Synced(Func<Task> action)
    {
        var completion = new TaskCompletionSource();
        QueueSynced(
        async () =>
        {
            await action();
            completion.SetResult();
        });
        await completion.Task;
    }
    private async Task<T> Synced<T>(Func<Task<T>> action)
    {
        var completion = new TaskCompletionSource<T>();
        QueueSynced(
        async () =>
        {
            completion.SetResult(await action());
        });
        await completion.Task;
    }
    private Task Synced(Action action) =>
        Synced(
        () =>
        {
            action();
            return Task.CompletedTask;
        });
    private Task<T> Synced<T>(Func<T> action) =>
        Synced(
        () =>
            Task.FromResult(action()));
    private Task<Guid> ConnectClientInternal(IClientBehavior client)
    {
        throw new NotImplementedException();
    }
    private Task<bool> DisconnectClientInternal(Guid clientId)
    {
        throw new NotImplementedException();
    }

    private void SendClientboundMessage(Func<EClientRole, IOption<IClientboundMessage>> messageGenerator)
    {
        throw new NotImplementedException();
    }
    public static LogicalServer StartNew(ServerStartArgs args)
    {
        // TODO: validate
        return new(args);
    }

    public async Task SyncedExecutor()
    {
        var reader = _resources.SyncChannel.Reader;
        await foreach (var action in reader.ReadAllAsync().ConfigureAwait(false)) { await action(); }
    }

    public async Task<Guid> ConnectClient(IClientBehavior client)
    {
        if (!IsRunning) throw _disposedException;
        return await Synced(() => ConnectClientInternal(client));
    }

    public async Task<bool> DisconnectClient(Guid clientId)
    {
        if (!IsRunning) throw _disposedException;
        return await Synced(() => DisconnectClientInternal(clientId));
    }

    public void Dispose()
    {
        _resources.Dispose();
        __disposableResources = null;
    }
}