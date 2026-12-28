// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// The keyboard of the player: which keys are held, and which ones went down or up since the last frame.
/// </summary>
/// <remarks>
/// Read it from <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>. A key is
/// named by its place on the keyboard, see <see cref="Scancode"/>.
/// </remarks>
[DebuggerTypeProxy(typeof(DebugView))]
public sealed class Keyboard
{
    private ScancodeSet _down;
    private ScancodeSet _pressedInFrame;
    private ScancodeSet _pressedInStep;
    private ScancodeSet _releasedInFrame;
    private ScancodeSet _releasedInStep;

    private bool _inStep;

    internal Keyboard()
    {
    }

    /// <summary>
    /// Tells whether the key is held down right now.
    /// </summary>
    /// <param name="key">The key to read.</param>
    /// <returns><see langword="true"/> while the player holds the key.</returns>
    public bool IsDown(Scancode key) => _down.Contains(key);

    /// <summary>
    /// Tells whether the key went down since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>. It is true once per press, even when the key is already up again.
    /// </summary>
    /// <param name="key">The key to read.</param>
    /// <returns><see langword="true"/> once for each press of the key.</returns>
    public bool WasPressed(Scancode key) => _inStep ? _pressedInStep.Contains(key) : _pressedInFrame.Contains(key);

    /// <summary>
    /// Tells whether the key went up since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>.
    /// </summary>
    /// <param name="key">The key to read.</param>
    /// <returns><see langword="true"/> once for each release of the key.</returns>
    public bool WasReleased(Scancode key) => _inStep ? _releasedInStep.Contains(key) : _releasedInFrame.Contains(key);

    internal void Apply(in Event e)
    {
        if (e.TryGetValue(out KeyPressed pressed))
        {
            _down.Add(pressed.Code);
            _pressedInFrame.Add(pressed.Code);
            _pressedInStep.Add(pressed.Code);
        }
        else if (e.TryGetValue(out KeyReleased released))
        {
            _down.Remove(released.Code);
            _releasedInFrame.Add(released.Code);
            _releasedInStep.Add(released.Code);
        }
    }

    internal void BeginStep() => _inStep = true;

    internal void EndFrame()
    {
        _pressedInFrame.Clear();
        _releasedInFrame.Clear();
    }

    internal void EndStep()
    {
        _inStep = false;
        _pressedInStep.Clear();
        _releasedInStep.Clear();
    }

    internal void ForgetPresses()
    {
        _pressedInFrame.Clear();
        _pressedInStep.Clear();
    }

    internal sealed class DebugView(Keyboard keyboard)
    {
        public Scancode[] Down
        {
            get
            {
                List<Scancode> down = [];

                for (int code = 0; code < ScancodeSet.Capacity; code++)
                {
                    if (keyboard.IsDown((Scancode)code))
                        down.Add((Scancode)code);
                }

                return [.. down];
            }
        }
    }
}
