namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
partial class LogicalServer
{
    private class DisposableResources(ServerStartArgs args) : IDisposable
    {
        public TimerManager Timers { get; } = new();
        public FZORunner FZORunner { get; } // TODO
        public Dictionary<Guid, IClientBehavior> ClientConnections { get; } = new();

        public Channel<Func<Task>> SyncChannel { get; } =
            Channel.CreateUnbounded<Func<Task>>(
            new()
            {
                AllowSynchronousContinuations = true,
                SingleReader = true,
                SingleWriter = false,
            });

        private async Task DisposeInternal()
        {
            _ = Timers.CancelAllTimers();
            SyncChannel.Writer.Complete();
        }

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
    }
}