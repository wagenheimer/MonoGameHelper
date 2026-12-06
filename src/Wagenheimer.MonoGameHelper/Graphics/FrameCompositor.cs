using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Wagenheimer.MonoGameHelper.Graphics;

/// <summary>Copies rendered frames on the GPU and draws an outgoing frame over the current scene.</summary>
public sealed class FrameCompositor
{
    private VertexPositionColorTexture[] _fadeQuad = Array.Empty<VertexPositionColorTexture>();

    /// <summary>Copies an unbound source into a separate target before drawing to the back buffer.</summary>
    /// <remarks>Call outside an active SpriteBatch. This operation leaves the back buffer bound.</remarks>
    public static void CopyToSnapshot(SpriteBatch batch, Texture2D source, RenderTarget2D snapshot)
    {
        var device = snapshot.GraphicsDevice;
        device.SetRenderTarget(snapshot);
        try
        {
            batch.Begin(SpriteSortMode.Deferred, BlendState.Opaque, SamplerState.LinearClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise);
            batch.Draw(source, snapshot.Bounds, Color.White);
            batch.End();
        }
        finally
        {
            device.SetRenderTarget(null);
        }
    }

    /// <summary>Draws the outgoing frame with premultiplied opacity from full at zero to clear at one.</summary>
    /// <remarks>Uses the current viewport. Supply an effect with texturing and vertex colors enabled.</remarks>
    public void DrawCrossFade(Texture2D snapshot, BasicEffect effect, float progress)
    {
        float alpha = 1f - progress;
        if (alpha <= .002f)
            return;

        EnsureFadeQuad();

        byte a = (byte)Math.Clamp(alpha * 255f, 0f, 255f);
        var tint = new Color(a, a, a, a);
        for (int i = 0; i < 4; i++)
            _fadeQuad[i].Color = tint;

        var device = snapshot.GraphicsDevice;
        effect.Projection = Matrix.Identity;
        effect.View = Matrix.Identity;
        effect.Texture = snapshot;
        effect.CurrentTechnique.Passes[0].Apply();

        device.BlendState = BlendState.AlphaBlend;
        device.DepthStencilState = DepthStencilState.None;
        device.RasterizerState = RasterizerState.CullNone;
        device.SamplerStates[0] = SamplerState.LinearClamp;
        device.DrawUserPrimitives(PrimitiveType.TriangleStrip, _fadeQuad, 0, 2);
    }

    private void EnsureFadeQuad()
    {
        if (_fadeQuad.Length == 4)
            return;

        _fadeQuad = new VertexPositionColorTexture[4];
        _fadeQuad[0] = new VertexPositionColorTexture(new Vector3(-1f, 1f, 0f), Color.White, new Vector2(0f, 0f));
        _fadeQuad[1] = new VertexPositionColorTexture(new Vector3(-1f, -1f, 0f), Color.White, new Vector2(0f, 1f));
        _fadeQuad[2] = new VertexPositionColorTexture(new Vector3(1f, 1f, 0f), Color.White, new Vector2(1f, 0f));
        _fadeQuad[3] = new VertexPositionColorTexture(new Vector3(1f, -1f, 0f), Color.White, new Vector2(1f, 1f));
    }

}
