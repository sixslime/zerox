namespace SixShaded.Matrim.Server.Messages;

public class UnknownMessageObjectException(object messageObject) : Exception
{
    public object MessageObject { get; } = messageObject;
}