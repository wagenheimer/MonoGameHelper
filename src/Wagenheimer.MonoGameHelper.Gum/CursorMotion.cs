using Microsoft.Xna.Framework;

namespace Wagenheimer.MonoGameHelper.Gum;

/// <summary>Frame displacement and tap/sliding distinction, independent of hardware.</summary>
internal sealed class CursorMotion
{
    private Point _previous;
    private Vector2 _pushPosition;
    public Point Delta { get; private set; }
    public bool Dragged { get; private set; }

    public void Sample(Point screen, Vector2 design, bool push)
    {
        Delta = screen - _previous;
        _previous = screen;
        if (push) { _pushPosition = design; Dragged = false; }
        else if (Vector2.DistanceSquared(design, _pushPosition) > 12 * 12) Dragged = true;
    }
}

