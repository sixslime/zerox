namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;

public partial class GameServer : IDisposable
{
    private class MessageFromClient
    {
        private readonly TaskCompletionSource<IServerResponse> _completionSource = new();
        public required EPlayerSide Sender { get; init; }
        public required IServerboundMessage Message { get; init; }
        public Task<IServerResponse> Response => _completionSource.Task;
        public bool Respond(IServerResponse response) => _completionSource.TrySetResult(response);
    }

}