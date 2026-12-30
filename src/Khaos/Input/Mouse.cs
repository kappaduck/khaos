// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// The mouse of the player: where it is, which buttons are held, and what moved or was clicked since the last frame.
/// </summary>
/// <remarks>
/// Read it from <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>. Positions
/// are in the size of the game, whatever the size of the window.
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
    /// Gets or sets a value indicating whether the cursor shows over the game. It is <see langword="true"/> by default.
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
    /// Gets how far the mouse moved since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>, in units of the game.
    /// </summary>
    /// <remarks>
    /// While the mouse is <see cref="Locked"/>, it is in the units of the mouse, so the player aims at the same speed in
    /// every size of window.
    /// </remarks>
    public Vector2 Delta => _inStep ? _deltaInStep : _deltaInFrame;

    /// <summary>
    /// Gets a value indicating whether the mouse is over the window. It is <see langword="false"/> until the mouse comes in.
    /// </summary>
    public bool InWindow { get; private set; }

    /// <summary>
    /// Gets or sets a value indicating whether the mouse is locked in the window. The cursor is hidden, and
    /// <see cref="Delta"/> keeps coming when the mouse would have reached an edge.
    /// </summary>
    /// <remarks>
    /// In the browser, it starts at the next click of the player, and Escape gives the cursor back.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The game has not started yet, or it has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Locked
    {
        get => unsafe (SDL3.GetWindowRelativeMouseMode(Window.Handle));
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowRelativeMouseMode(Window.Handle, value)));
    }

    /// <summary>
    /// Gets where the mouse is, in the size of the game. It is outside the game when the mouse is over a bar.
    /// </summary>
    public Point Position { get; private set; }

    /// <summary>
    /// Gets how far the wheel turned since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>. Y is positive away from the player, and X is positive to the right.
    /// </summary>
    public Vector2 Wheel => _inStep ? _wheelInStep : _wheelInFrame;

    /// <summary>
    /// Gets how many whole notches the wheel turned since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>, positive away from the player.
    /// </summary>
    /// <remarks>
    /// A touchpad turns by small parts of a notch, which add up here until they make one.
    /// </remarks>
    public int WheelNotches => _inStep ? _notchesInStep : _notchesInFrame;

    internal int LastNotches { get; private set; }

    private Window Window
    {
        get => field ?? throw new InvalidOperationException("The mouse is not ready yet. Use it from Initialize or later.");
        set;
    }

    /// <summary>
    /// Tells whether the button is held down right now.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns><see langword="true"/> while the player holds the button.</returns>
    public bool IsDown(MouseButton button) => (_down & MaskOf(button)) != 0;

    /// <summary>
    /// Tells whether the button went down since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>. It is true once per press, even when the button is already up again.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns><see langword="true"/> once for each press of the button.</returns>
    public bool WasPressed(MouseButton button) => ((_inStep ? _pressedInStep : _pressedInFrame) & MaskOf(button)) != 0;

    /// <summary>
    /// Tells whether the button went down since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>, and gives where the mouse was at that moment.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <param name="position">
    /// Where the button went down, in the size of the game. <see cref="Position"/> may be further, since the mouse goes on
    /// moving after a click.
    /// </param>
    /// <returns><see langword="true"/> once for each press of the button.</returns>
    public bool WasPressed(MouseButton button, out Point position)
    {
        bool pressed = WasPressed(button);
        position = pressed ? _pressedAt[IndexOf(button)] : default;

        return pressed;
    }

    /// <summary>
    /// Tells whether the button went up since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns><see langword="true"/> once for each release of the button.</returns>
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
