namespace SixShaded.FourZeroOne.Axois.Infinite.API;
using u.Constructs.Ability;

public interface IAbility
{
    public RecursiveMetaDefinition<Rog>? EnvironmentPremod { get; }
    public IRoveggi<uAbility> ToRoveggi();
}