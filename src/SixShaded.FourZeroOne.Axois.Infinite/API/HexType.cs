namespace SixShaded.FourZeroOne.Axois.Infinite.API;

public abstract record HexType
{
    public static HexType Open() => new OpenHex();
    public static HexType Wall() => new WallHex();
    public static HexType Control() => new ControlHex();

    public static HexType Base(string ownerKey) =>
        new BaseHex
        {
            OwnerKey = ownerKey
        };
    internal record OpenHex : HexType
    { }

    internal record WallHex : HexType
    { }

    internal record ControlHex : HexType
    { }

    internal record BaseHex : HexType
    {
        public required string OwnerKey { get; init; }
    }
}