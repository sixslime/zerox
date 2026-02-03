namespace SixShaded.Wania.Server.Internal.Logical;

public abstract record EStartGameError
{
    public record InvalidIndexFound : EStartGameError
    {
        public enum EIndexType
        {
            Ability,
            Passive,
            GameModifier,
            Arena,
        }

        public required int Value { get; init; }
        public required int MaxValue { get; init; }
        public required EIndexType Type { get; init; }
    }
}