namespace SixShaded.MinimaFZO;

using MorseCode.ITask;

public record MinimaOrigin : IStateFZO.IOrigin
{
    public required Kor Program { get; init; }
    public required IMemoryFZO InitialMemory { get; init; }
}