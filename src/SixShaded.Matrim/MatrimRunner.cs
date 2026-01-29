namespace SixShaded.Matrim;

// uses ShapeEngine v4.0.4
using System.Drawing;
using ShapeEngine.Color;
using ShapeEngine.Core;
using ShapeEngine.Core.Structs;
using ShapeEngine.StaticLib.Drawing;

public static class MatrimRunner
{
    public static void Run()
    {
        var windowSettings =
            new WindowSettings
            {
                Title = "Shape Engine Examples",
                Topmost = false,
                FullscreenAutoRestoring = true,
                WindowBorder = WindowBorder.Resizabled,
                WindowMinSize = new(480, 270),
                WindowSize = new(960, 540),
                Monitor = 0,
                FrameRateLimit = 30,
                WindowOpacity = 1f,
                MouseEnabled = true,
                MouseVisible = false,
                Msaa4x = true,
                HighDPI = false,
                FramebufferTransparent = false,
                Vsync = true,
                MaxFramerate = 200,
                MinFramerate = 10,
            };
        var game = new MyGameClass(GameSettings.StretchMode, windowSettings);
        _ = game.Run();
    }

    public static void Test()
    { }
}

public class MyGameClass : Game
{
    public MyGameClass(GameSettings gameSettings, WindowSettings windowSettings) : base(gameSettings, windowSettings)
    { }

    protected override void DrawGame(ScreenInfo game)
    {
        game.Area.Draw(new(Color.DarkOliveGreen));
        game.Area.DrawLines(12f, new(Color.AntiqueWhite));
        game.MousePos.Draw(24f, new(Color.Lime), 36);
    }
}