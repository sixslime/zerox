namespace SixShaded.Matrim.Server.Messages;

public class UnexpectedServerResponseException(IServerResponse serverResponse) : Exception
{
    public IServerResponse ServerResponse { get; } = serverResponse;
}