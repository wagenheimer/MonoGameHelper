using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Wagenheimer.MonoGameHelper.Input;

namespace Wagenheimer.MonoGameHelper.UI;

/// <summary>Draws a gamepad cursor in the post-UI overlay using caller-owned artwork.</summary>
public sealed class VirtualCursorOverlay(
    InputHelperManager input,
    Texture2D texture,
    Rectangle? source = null) : IPostUiDrawable
{
    public int PostUiLayer => PostUiLayers.Pointer;
    public bool IsPostUiVisible => input.CursorManager.IsVirtualCursorVisible;

    /// <summary>Draws the cursor at its current design-space position.</summary>
    public void DrawPostUi(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(texture, input.VirtualCursor.Position, source, Color.White);
    }
}
