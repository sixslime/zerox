namespace SixShaded.Wania.Server.Internal.Logical;

using Shared.MessageData.InGame;
internal abstract record EServerPhase
{
    public sealed record InGame : EServerPhase
    {
        public required FZORunner GameRunner { get; init; }
        public required IOption<IOption<PendingRequest>> UndoRequest { get; init; }
        public required IOption<IOption<PendingRequest>> DrawRequest { get; init; }
    }

    public sealed record Pregame : EServerPhase
    {
        public required PregameSelectionRunner PregameSelectionRunner { get; init; }
    }

    public sealed record WaitingForPlayers : EServerPhase
    {
        /// <summary>
        ///     Does not exceed 2.
        /// </summary>
        public required List<ClientManager.IClientHandle> ConnectedPlayers { get; init; }
    }
}