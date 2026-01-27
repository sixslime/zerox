namespace SixShaded.Matrim.Server.Messages;

public class UnknownMessageObjectException(IServerResponse serverResponse) : Exception
{
    public IServerResponse ServerResponse { get; } = serverResponse;
}