namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record DrawDeniedMessage : IClientboundMessage
{
    /// <summary>
    ///     None if timed out.
    /// </summary>
    public required IOption<EPlayerSide> DenyingSide { get; init; }
}