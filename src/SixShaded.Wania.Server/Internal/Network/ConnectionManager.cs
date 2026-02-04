namespace SixShaded.Wania.Server.Internal.Network;
using System.Collections.Concurrent;

internal class ConnectionManager
{
    // Thread-safe collection to store Connection IDs
    private readonly ConcurrentDictionary<string, bool> _connections = new();

    public void AddConnection(string connectionId)
    {
        _connections.TryAdd(connectionId, true);
    }

    public void RemoveConnection(string connectionId)
    {
        _connections.TryRemove(connectionId, out _);
    }

    public string? GetRandomConnectionId()
    {
        var keys = _connections.Keys.ToList();
        if (keys.Count == 0) return null;

        var random = new Random();
        return keys[random.Next(keys.Count)];
    }
}