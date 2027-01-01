// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using System.Diagnostics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// The keyboard, with the keys that are down and the ones that just went down or up.
/// </summary>
/// <remarks>
/// Read it in <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>.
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
    /// Checks whether the key is down.
    /// </summary>
    /// <param name="key">The key to check.</param>
    /// <returns><see langword="true"/> while the player holds it.</returns>
    public bool IsDown(Scancode key) => _down.Contains(key);

    /// <summary>
    /// Checks whether the key just went down.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <param name="key">The key to check.</param>
    /// <returns><see langword="true"/> once for each press.</returns>
    public bool WasPressed(Scancode key) => _inStep ? _pressedInStep.Contains(key) : _pressedInFrame.Contains(key);

    /// <summary>
    /// Checks whether the key just went up.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <param name="key">The key to check.</param>
    /// <returns><see langword="true"/> once for each release.</returns>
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
