namespace SixShaded.Wania.Server.Internal.Logical;

internal interface IServerConnection
{
    public bool IsActive { get; }
    public void Disconnect();
    public Shared.Messages.IServerResponse SendMessage(Shared.Messages.IServerboundMessage message);
}
