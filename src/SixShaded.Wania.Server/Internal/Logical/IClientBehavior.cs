namespace SixShaded.Wania.Server.Internal.Logical;

internal interface IClientBehavior
{
    public void OnConnect(IServerConnection serverConnection);
    public void RecieveMessage(Shared.Messages.IClientboundMessage message);
    public void OnDisconnect();
}
