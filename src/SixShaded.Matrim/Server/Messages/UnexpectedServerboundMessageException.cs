namespace SixShaded.Matrim.Server.Messages;

public class UnexpectedServerboundMessageException(IServerboundMessage serverboundMessage) : Exception
{
    public IServerboundMessage ServerboundMessage { get; } = serverboundMessage;
}