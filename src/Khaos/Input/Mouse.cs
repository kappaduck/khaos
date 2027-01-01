// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// The mouse, with its place, its buttons and its wheel.
/// </summary>
/// <remarks>
/// Read it in <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>. Places are in
/// units of the game, whatever the size of the window.
/// </remarks>
public sealed class Mouse
{
    private const int FirstButton = 1;
    private const int LastButton = 32;

    private readonly Point[] _pressedAt = new Point[LastButton];

    private bool _inStep;
    private uint _down;

    private Vector2 _deltaInFrame;
    private Vector2 _deltaInStep;
    private int _notchesInFrame;
    private int _notchesInStep;
    private float _partOfNotch;
    private uint _pressedInFrame;
    private uint _pressedInStep;
    private uint _releasedInFrame;
    private uint _releasedInStep;
    private Vector2 _wheelInFrame;
    private Vector2 _wheelInStep;

    internal Mouse()
    {
    }

    /// <summary>
    /// Whether the cursor shows over the game. <see langword="true"/> by default.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game has not started yet, or it has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool CursorVisible
    {
        get
        {
            Window.ThrowIfNotOpen();
            GameThread.ThrowIfNotCurrent();

            return SDL3.CursorVisible();
        }

        set
        {
            Window.ThrowIfNotOpen();
            GameThread.ThrowIfNotCurrent();

            SDL3.ThrowIfFailed(value ? SDL3.ShowCursor() : SDL3.HideCursor());
        }
    }

    /// <summary>
    /// How far the mouse just moved, in units of the game.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame. While
    /// the mouse is <see cref="Locked"/>, it counts in its own units, so the player aims at the same speed in every
    /// size of window.
    /// </remarks>
    public Vector2 Delta => _inStep ? _deltaInStep : _deltaInFrame;

    /// <summary>
    /// Whether the mouse is over the window.
    /// </summary>
    public bool InWindow { get; private set; }

    /// <summary>
    /// Whether the mouse stays in the window, with its cursor hidden. <see cref="Delta"/> then has no edge to stop it,
    /// such as to look around.
    /// </summary>
    /// <remarks>
    /// In the browser, it starts at the next click of the player, and Escape ends it.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The game has not started yet, or it has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Locked
    {
        get => unsafe (SDL3.GetWindowRelativeMouseMode(Window.Handle));
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowRelativeMouseMode(Window.Handle, value)));
    }

    /// <summary>
    /// Where the mouse is, in units of the game. It is outside of the game when the mouse is over a bar around it.
    /// </summary>
    public Point Position { get; private set; }

    /// <summary>
    /// How far the wheel just turned. Y is positive away from the player, and X is positive to the right.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    public Vector2 Wheel => _inStep ? _wheelInStep : _wheelInFrame;

    /// <summary>
    /// How many notches the wheel just turned, positive away from the player.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame. The
    /// small moves of a touchpad add up until they make a notch.
    /// </remarks>
    public int WheelNotches => _inStep ? _notchesInStep : _notchesInFrame;

    internal int LastNotches { get; private set; }

    private Window Window
    {
        get => field ?? throw new InvalidOperationException("The mouse is not ready yet. Use it from Initialize or later.");
        set;
    }

    /// <summary>
    /// Checks whether the button is down.
    /// </summary>
    /// <param name="button">The button to check.</param>
    /// <returns><see langword="true"/> while the player holds it.</returns>
    public bool IsDown(MouseButton button) => (_down & MaskOf(button)) != 0;

    /// <summary>
    /// Checks whether the button just went down.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <param name="button">The button to check.</param>
    /// <returns><see langword="true"/> once for each press.</returns>
    public bool WasPressed(MouseButton button) => ((_inStep ? _pressedInStep : _pressedInFrame) & MaskOf(button)) != 0;

    /// <summary>
    /// Checks whether the button just went down, and gives the place.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <param name="button">The button to check.</param>
    /// <param name="position">
    /// Where the button went down, in units of the game. <see cref="Position"/> can already be further.
    /// </param>
    /// <returns><see langword="true"/> once for each press.</returns>
    public bool WasPressed(MouseButton button, out Point position)
    {
        bool pressed = WasPressed(button);
        position = pressed ? _pressedAt[IndexOf(button)] : default;

        return pressed;
    }

    /// <summary>
    /// Checks whether the button just went up.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <param name="button">The button to check.</param>
    /// <returns><see langword="true"/> once for each release.</returns>
    public bool WasReleased(MouseButton button) => ((_inStep ? _releasedInStep : _releasedInFrame) & MaskOf(button)) != 0;

    internal void Apply(in Event e)
    {
        if (e is MouseMoved moved)
        {
            Position = moved.Position;
            _deltaInFrame += moved.Delta;
            _deltaInStep += moved.Delta;
        }
        else if (e is MouseButtonPressed pressed)
        {
            uint button = MaskOf(pressed.Button);

            Position = pressed.Position;

            _down |= button;
            _pressedInFrame |= button;
            _pressedInStep |= button;

            if (button != 0)
                _pressedAt[IndexOf(pressed.Button)] = pressed.Position;
        }
        else if (e is MouseButtonReleased released)
        {
            uint button = MaskOf(released.Button);

            Position = released.Position;

            _down &= ~button;
            _releasedInFrame |= button;
            _releasedInStep |= button;
        }
        else if (e is MouseWheelScrolled scrolled)
        {
            Position = scrolled.Position;

            _wheelInFrame += scrolled.Delta;
            _wheelInStep += scrolled.Delta;

            AddNotches(scrolled.Delta.Y);
        }
        else if (e is MouseEntered)
        {
            InWindow = true;
        }
        else if (e is MouseExited)
        {
            InWindow = false;
        }
    }

    internal void Attach(Window window) => Window = window;

    internal void BeginStep() => _inStep = true;

    internal void EndFrame()
    {
        _deltaInFrame = Vector2.Zero;
        _notchesInFrame = 0;
        _pressedInFrame = 0;
        _releasedInFrame = 0;
        _wheelInFrame = Vector2.Zero;
    }

    internal void EndStep()
    {
        _inStep = false;

        _deltaInStep = Vector2.Zero;
        _notchesInStep = 0;
        _pressedInStep = 0;
        _releasedInStep = 0;
        _wheelInStep = Vector2.Zero;
    }

    internal void ForgetPresses()
    {
        _deltaInFrame = Vector2.Zero;
        _deltaInStep = Vector2.Zero;

        _notchesInFrame = 0;
        _notchesInStep = 0;
        _partOfNotch = 0f;

        _pressedInFrame = 0;
        _pressedInStep = 0;

        _wheelInFrame = Vector2.Zero;
        _wheelInStep = Vector2.Zero;
    }

    internal bool TryGetHeldButton(out MouseButton button)
    {
        if (_down == 0)
        {
            button = default;
            return false;
        }

        button = (MouseButton)(BitOperations.TrailingZeroCount(_down) + FirstButton);
        return true;
    }

    private void AddNotches(float turned)
    {
        _partOfNotch += turned;

        int whole = (int)_partOfNotch;
        _partOfNotch -= whole;

        _notchesInFrame += whole;
        _notchesInStep += whole;
        LastNotches = whole;
    }

    private static int IndexOf(MouseButton button) => (int)button - FirstButton;

    private static uint MaskOf(MouseButton button) => (int)button is >= FirstButton and <= LastButton ? 1u << IndexOf(button) : 0;
}
