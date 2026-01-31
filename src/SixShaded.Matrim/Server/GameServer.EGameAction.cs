namespace SixShaded.Matrim.Server;

using System.Threading.Channels;
using Messages;
using Internal;
using Messages.Clientbound;
using System.Diagnostics;
using System.Collections.Concurrent;

public partial class GameServer
{
    private abstract record EGameAction
    {
        public sealed record DoTurn : EGameAction
        {
            public required IResult<TurnSnapshot, GameEndSnapshot> NewTurn { get; init; }
            public required bool Passed { get; init; }
        }

        public sealed record UndoTurn : EGameAction;

        public sealed record DrawGame : EGameAction;

        public sealed record Forfeit : EGameAction
        {
            public required EPlayerSide Forfeiter { get; init; }
        }

        public required TurnCode TurnCode { get; init; }
    }
}