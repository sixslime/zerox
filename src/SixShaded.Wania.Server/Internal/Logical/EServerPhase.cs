namespace SixShaded.Wania.Server.Internal.Logical;

internal abstract record EServerPhase
{
    public sealed record InGame : EServerPhase
    {
        public required FZORunner GameRunner { get; init; }
    }

    public sealed record Pregame : EServerPhase
    {
        // TODO
    }

    public sealed record WaitingForPlayers : EServerPhase
    {
        /// <summary>
        ///     Does not exceed 2.
        /// </summary>
        public required List<ClientManager.IClientHandle> ConnectedPlayers { get; init; }
    }
}