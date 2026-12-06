#nullable enable
using System;
using Microsoft.Xna.Framework;
using Wagenheimer.MonoGameHelper.Common;
using Wagenheimer.MonoGameHelper.Input;
using Wagenheimer.MonoGameHelper.Layout;
using global::Gum.Wireframe;

namespace Wagenheimer.MonoGameHelper.Gum;

/// <summary>Routes mouse, touch, and the helper's virtual gamepad pointer to Gum Forms.</summary>
public readonly record struct GumMousePointer(Vector2 Position, bool Pressed, bool Down, bool Released, int ScrollDelta);

/// <summary>Adapts the helper pointer to Gum Forms in DesignViewport coordinates.</summary>
public sealed class InputHelperCursor : ICursor
{
    private const float DoubleClickSeconds = 0.25f;

    private readonly InputHelperManager _input;
    private readonly Func<GumMousePointer> _readMouse;
    private GumMousePointer _mouse;

    private double _gameTime;
    private double _lastClickTime = -999d;
    private double _lastPushTime = -999d;
    private bool _doubleClick;
    private readonly CursorMotion _motion = new();

    public InputHelperCursor(InputHelperManager input, Func<GumMousePointer> readMouse)
    {
        ArgumentNullException.ThrowIfNull(input);
        _input = input;
        _readMouse = readMouse ?? throw new ArgumentNullException(nameof(readMouse));
    }

    private bool VirtualPointer => _input.ActiveDevice is InputDeviceType.GamePad or InputDeviceType.Touch;

    private Vector2 DesignPosition => VirtualPointer
        ? _input.VirtualCursor.Position
        : DesignViewport.ToDesign(_mouse.Position);

    public int X { get; private set; }

    public int Y { get; private set; }

    public int XChange => _motion.Delta.X;

    public int YChange => _motion.Delta.Y;

    public int ScrollWheelChange { get; private set; }

    public float ZVelocity => ScrollWheelChange;

    public bool PrimaryPush => VirtualPointer ? _input.VirtualCursor.IsLeftJustPressed : _mouse.Pressed;

    public bool PrimaryDown => VirtualPointer ? _input.VirtualCursor.IsLeftDown : _mouse.Down;

    public bool PrimaryClick => VirtualPointer ? _input.VirtualCursor.IsLeftJustReleased : _mouse.Released;

    public bool PrimaryClickNoSlide => PrimaryClick &&
        (LastInputDevice != InputDevice.TouchScreen || !_motion.Dragged);

    public bool PrimaryDoubleClick => _doubleClick;

    public bool PrimaryDoublePush => false;

    public bool SecondaryPush => false;

    public bool SecondaryDown => false;

    public bool SecondaryClick => false;

    public bool SecondaryDoubleClick => false;

    public bool MiddlePush => false;

    public bool MiddleDown => false;

    public bool MiddleClick => false;

    public bool MiddleDoubleClick => false;

    public Cursors? CustomCursor
    {
        get => null;
        set { /* Hardware cursor is managed by HybridCursorManager. */ }
    }

    public InputDevice LastInputDevice => _input.ActiveDevice == InputDeviceType.Touch
        ? InputDevice.TouchScreen
        : InputDevice.Mouse;

    public InteractiveGue? WindowPushed { get; set; }

    public InteractiveGue? VisualRightPushed { get; set; }

    [Obsolete("Use VisualOver")]
    public InteractiveGue? WindowOver
    {
        get => VisualOver;
        set => VisualOver = value;
    }

    public InteractiveGue? VisualOver { get; set; }

    public float XRespectingGumZoomAndBounds() => DesignPosition.X;

    public float YRespectingGumZoomAndBounds() => DesignPosition.Y;

    public void Activity(double currentGameTimeTotalSeconds)
    {
        _mouse = _readMouse();
        var design = DesignPosition;

        X = (int)MathF.Round(DesignViewport.ToScreen(design).X);
        Y = (int)MathF.Round(DesignViewport.ToScreen(design).Y);
        _motion.Sample(new Point(X, Y), design, PrimaryPush);
        if (PrimaryPush) _lastPushTime = currentGameTimeTotalSeconds;
        ScrollWheelChange = _mouse.ScrollDelta;

        _doubleClick = PrimaryClick && (currentGameTimeTotalSeconds - _lastClickTime) <= DoubleClickSeconds;
        if (PrimaryClick)
            _lastClickTime = currentGameTimeTotalSeconds;

        _gameTime = currentGameTimeTotalSeconds;
    }

    public double CurrentTime => _gameTime;

    public double LastPrimaryClickTime => _lastClickTime;

    public double LastPrimaryPushTime => _lastPushTime;
}

