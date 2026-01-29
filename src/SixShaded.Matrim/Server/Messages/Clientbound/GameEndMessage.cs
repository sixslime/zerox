namespace SixShaded.Matrim.Server.Messages.Clientbound;

public sealed record GameEndMessage : IClientboundMessage
{
    public required EProcessorHalt.Completed Result { get; init; }
}