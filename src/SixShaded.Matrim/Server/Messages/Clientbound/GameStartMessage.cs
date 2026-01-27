namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record GameStartMessage : IClientboundMessage
{
    public required EPlayerSide PlayingSide { get; init; }
    public required IStateFZO GameState { get; init; }
}