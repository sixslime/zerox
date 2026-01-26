namespace SixShaded.FourZeroOne.FZOSpec;

public abstract record EKorssaMutation
{
    public required Kor Result { get; init; }

    public sealed record Identity : EKorssaMutation
    {
        public IOption<EStateImplemented> RepresentsImplementation { get; init; } = new None<EStateImplemented>();
    }

    public sealed record MellsanoApply : EKorssaMutation
    {
        public required Mel Mellsano { get; init; }
    }
}