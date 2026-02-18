namespace SixShaded.Wania.Server.Internal.Logical;

using System.Threading.Channels;
partial class LogicalServer
{
    private class DisposableResources(ServerStartArgs args) : IAsyncDisposable
    {
        public TimerManager Timers { get; } = new();
        public FZORunner FZORunner { get; } // TODO
        public Dictionary<Guid, IClientBehavior> ClientConnections { get; } = new();
        public SyncedExecutor Sync { get; } = new();

        public async ValueTask DisposeAsync()
        {
            _ = Timers.CancelAllTimers();
            await Timers.DisposeAsync();
            await Sync.DisposeAsync();
        }
    }
}