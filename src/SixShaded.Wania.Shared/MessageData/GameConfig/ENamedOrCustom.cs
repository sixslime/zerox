namespace SixShaded.Wania.Shared.MessageData.GameConfig;

/// <summary>
/// This exists so that a bunch of data doesn't need to be sent for named config options.
/// </summary>
public abstract record ENamedOrCustom<T>
{
    public sealed record Named : ENamedOrCustom<T>
    {
        public required string Identifier { get; init; }
    }

    public sealed record Custom : ENamedOrCustom<T>
    {
        public required T CustomInfo { get; init; }
    }
}