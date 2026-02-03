namespace SixShaded.Wania.Server.Internal.Logical;

public interface IClient
{
    public void Initialize(IServerMessenger server);
    public void RecieveMessageFromServer(Shared.Messages.IClientboundMessage message);
}