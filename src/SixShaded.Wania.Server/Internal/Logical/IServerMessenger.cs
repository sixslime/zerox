namespace SixShaded.Wania.Server.Internal.Logical;

using SixShaded.Wania.Shared.Messages;

public interface IServerMessenger
{
    public Task<IServerResponse> SendMessage(IServerboundMessage message);
}