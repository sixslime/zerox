namespace SixShaded.Wania.Shared.MessageData.GameConfig;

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