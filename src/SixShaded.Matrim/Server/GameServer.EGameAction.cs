namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;

public partial class GameServer : IDisposable
{
    private abstract record EGameAction
    {
        public required TurnCode TurnCode { get; init; }
        public sealed record DoTurn : EGameAction
        {
            public required TurnSnapshot NewTurn { get; init; }
            public required bool Passed { get; init; } = false;
        }
        public sealed record EndGame : EGameAction
        {
            public required GameEndSnapshot Snapshot { get; init; }
        }
        public sealed record UndoTurn : EGameAction;
    }
    
}