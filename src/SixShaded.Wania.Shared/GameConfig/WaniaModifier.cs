namespace SixShaded.Wania.Shared.GameConfig;

public sealed class WaniaModifier
{
    private WaniaModifier() { }
    public required string Identifier { get; init; }
    public required InfiniteAPI.GameModifier Modifier { get; init; }
    public override bool Equals(object? obj) => obj is WaniaModifier other && other.Identifier == Identifier;
    public override int GetHashCode() => Identifier.GetHashCode();

    #region Static

    public static readonly WaniaModifier NEO =
        new()
        {
            Identifier = "neo",
            Modifier =
                new()
                {
                    Definition = _ => throw new NotImplementedException();
                }
        };

    #endregion
}