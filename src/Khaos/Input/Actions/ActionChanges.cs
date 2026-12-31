// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Input.Actions;

internal sealed class ActionChanges(int actions)
{
    private readonly ulong[] _pressed = new ulong[InputSlots.Count];
    private readonly double[] _pressedAt = new double[InputSlots.Count * actions];
    private readonly ulong[] _released = new ulong[InputSlots.Count];

    private uint _anyPressed;
    private bool _changed;
    private ActionClock _clock;

    internal ActionClock Clock => _clock;

    internal bool AnyPressed(int slot) => (_anyPressed & (1u << slot)) != 0;

    internal bool Begin(float seconds)
    {
        _clock.Advance(seconds);

        if (!_changed)
            return false;

        for (int slot = 0; slot < InputSlots.Count; slot++)
            Start(slot, _pressed[slot]);

        return true;
    }

    internal bool End()
    {
        if (!_changed)
            return false;

        _changed = false;
        _anyPressed = 0;

        Array.Clear(_pressed);
        Array.Clear(_released);

        return true;
    }

    internal void ForgetPresses()
    {
        _anyPressed = 0;
        Array.Clear(_pressed);
    }

    internal float HeldFor(int slot, int action) => _clock.Since(_pressedAt[PlaceOf(slot, action)]);

    internal void MarkAnyPressed(int seat)
    {
        _changed = true;
        _anyPressed |= (1u << InputSlots.Everyone) | (1u << seat);
    }

    internal void MarkChanged() => _changed = true;

    internal void Press(int slot, ulong pressed)
    {
        _changed = true;
        _pressed[slot] |= pressed;

        Start(slot, pressed);
    }

    internal void Release(int slot, ulong released)
    {
        _changed = true;
        _released[slot] |= released;
    }

    internal void Start(int slot, ulong started)
    {
        for (; started != 0; started &= started - 1)
            _pressedAt[PlaceOf(slot, BitOperations.TrailingZeroCount(started))] = _clock.Now;
    }

    internal bool WasPressed(int slot, ulong action) => (_pressed[slot] & action) != 0;

    internal bool WasReleased(int slot, ulong action) => (_released[slot] & action) != 0;

    private int PlaceOf(int slot, int action) => (slot * actions) + action;
}
