namespace SixShaded.Matrim.Server.Messages;

public class UnexpectedClientboundMessageException(IClientboundMessage clientboundMessage) : Exception
{
    public IClientboundMessage ClientboundMessage { get; } = clientboundMessage;
}