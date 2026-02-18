namespace SixShaded.SixLib.GFunc;

internal class SyncManager
{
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
}