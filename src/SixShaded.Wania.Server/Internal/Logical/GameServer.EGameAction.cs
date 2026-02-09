namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData;
using Shared.MessageData.InGame;

partial class GameServer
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