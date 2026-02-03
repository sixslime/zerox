namespace SixShaded.Wania.Server.Internal;

public interface IClient
{
    public void Initialize(IServerMessenger server);
    public void RecieveMessageFromServer(Shared.Messages.IClientboundMessage message);
}