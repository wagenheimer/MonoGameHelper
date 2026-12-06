using System.Buffers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Wagenheimer.MonoGameHelper.Graphics;

/// <summary>Uploads tightly packed RGBA8 pixels in strips on the graphics thread.</summary>
public static class TextureStripUpload
{
    /// <summary>Uploads one strip and returns the first row still awaiting upload.</summary>
    /// <remarks>The callback copies pixels into the supplied buffer starting at index zero.
    /// A budget smaller than one row still uploads one complete row.</remarks>
    public static int UploadNext(Texture2D texture, int firstRow, int byteBudget,
        Action<byte[], int, int> copyPixels)
    {
        ArgumentNullException.ThrowIfNull(texture);
        ArgumentNullException.ThrowIfNull(copyPixels);
        ArgumentOutOfRangeException.ThrowIfNegative(firstRow);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(firstRow, texture.Height);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(byteBudget);

        int stride = checked(texture.Width * 4);
        int rows = Math.Min(Math.Max(1, byteBudget / stride), texture.Height - firstRow);
        int size = rows * stride;
        byte[] strip = ArrayPool<byte>.Shared.Rent(size);
        try
        {
            copyPixels(strip, checked(firstRow * stride), size);
            texture.SetData(0, new Rectangle(0, firstRow, texture.Width, rows), strip, 0, size);
            return firstRow + rows;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(strip);
        }
    }
}
