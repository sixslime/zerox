namespace SixShaded.FourZeroOne.Handles;

using FZOSpec;
internal static class Extensions
{
    public static IKorssaContext ToHandle(this FZOSpec.IProcessorFZO.IKorssaContext implementation) => new Defined.KorssaContextHandle(implementation);
    public static IMemory ToHandle(this FZOSpec.IMemoryFZO implementation) => new Defined.MemoryHandle(implementation);
    public static IInput ToHandle(this FZOSpec.IInputFZO implementation) => new Defined.InputHandle(implementation);
}