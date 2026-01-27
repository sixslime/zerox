namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record GameStartMessage : IClientboundMessage
{
    public required EPlayerSide ClientRepresents { get; init; }
    public required IStateFZO InitialState { get; init; }
}