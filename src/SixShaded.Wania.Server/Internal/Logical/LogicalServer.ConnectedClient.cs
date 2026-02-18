namespace SixShaded.Wania.Server.Internal.Logical;

internal partial class LogicalServer
{
    private class ClientConnection
    {
        public required IClientBehavior Client { get; set; }
        public required IOption<Shared.MessageData.EClientRole> Role { get; set; }
    }
}
