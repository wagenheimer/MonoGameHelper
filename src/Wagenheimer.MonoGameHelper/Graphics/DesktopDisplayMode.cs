using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Wagenheimer.MonoGameHelper.Graphics;

/// <summary>Applies DesktopGL borderless fullscreen changes on the game thread.</summary>
public static class DesktopDisplayMode
{
    /// <summary>Enters borderless fullscreen at the supplied display size.</summary>
    public static void EnterBorderless(GraphicsDeviceManager manager, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        manager.HardwareModeSwitch = false;
        manager.PreferredBackBufferWidth = width;
        manager.PreferredBackBufferHeight = height;
        manager.IsFullScreen = true;
        manager.ApplyChanges();
        RestoreBackBufferViewport(manager.GraphicsDevice);
    }

    /// <summary>Leaves fullscreen before applying the desired window dimensions.</summary>
    public static void EnterWindowed(GraphicsDeviceManager manager, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        manager.HardwareModeSwitch = false;
        manager.IsFullScreen = false;
        manager.ApplyChanges();
        manager.PreferredBackBufferWidth = width;
        manager.PreferredBackBufferHeight = height;
        manager.ApplyChanges();
        RestoreBackBufferViewport(manager.GraphicsDevice);
    }

    /// <summary>Reasserts the full viewport while rendering to the back buffer.</summary>
    public static void RestoreBackBufferViewport(GraphicsDevice device)
    {
        var parameters = device.PresentationParameters;
        if (device.Viewport.Width != parameters.BackBufferWidth ||
            device.Viewport.Height != parameters.BackBufferHeight)
            device.Viewport = new Viewport(0, 0, parameters.BackBufferWidth, parameters.BackBufferHeight);
    }
}
