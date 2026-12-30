// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

internal sealed class InputActionTable
{
    private const int MaxActions = 64;

    private readonly InputBinding[][] _bindings;
    private readonly ulong[] _down = new ulong[InputSlots.Count];
    private readonly ActionChanges _frame;
    private readonly InputActionIndex _index = new();
    private readonly InputActionKind[] _kinds;
    private readonly string[] _names;
    private readonly InputActionReader _reader;
    private readonly InputBinding[][] _started;
    private readonly ActionChanges _step;

    private bool _inStep;

    internal InputActionTable(ReadOnlySpan<InputActionDefinition> definitions, Keyboard keyboard, Mouse mouse, GamepadSeats gamepads)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(definitions.Length, MaxActions);

        _bindings = new InputBinding[definitions.Length][];
        _started = new InputBinding[definitions.Length][];

        _frame = new ActionChanges(definitions.Length);
        _step = new ActionChanges(definitions.Length);

        _reader = new InputActionReader(_bindings, keyboard, mouse, gamepads);
        _kinds = new InputActionKind[definitions.Length];
        _names = new string[definitions.Length];

        for (int action = 0; action < definitions.Length; action++)
        {
            _names[action] = definitions[action].Name;
            _kinds[action] = definitions[action].Kind;
            _bindings[action] = definitions[action].Bindings;
            _started[action] = definitions[action].Bindings;
        }

        Everyone = new InputActions(this, InputSlots.Everyone);

        _index.Rebuild(_bindings);
    }

    internal int Count => _kinds.Length;

    internal InputActions Everyone { get; }

    internal int KeyboardSeat => _reader.KeyboardSeat;

    private ulong AllActions => Count == MaxActions ? ulong.MaxValue : (1UL << Count) - 1;

    private ActionChanges Changes => _inStep ? _step : _frame;

    internal bool AnyPressed(int slot) => Changes.AnyPressed(slot);

    internal void Apply(in Event e)
    {
        if (e.TryGetValue(out KeyPressed keyPressed))
        {
            MarkAnyPressed(KeyboardSeat);
            Refresh(KeyboardSeat, _index.Of(keyPressed.Code));
        }
        else if (e.TryGetValue(out KeyReleased keyReleased))
        {
            Refresh(KeyboardSeat, _index.Of(keyReleased.Code));
        }
        else if (e.TryGetValue(out MouseButtonPressed mousePressed))
        {
            MarkAnyPressed(KeyboardSeat);
            Refresh(KeyboardSeat, _index.Of(mousePressed.Button));
        }
        else if (e.TryGetValue(out MouseButtonReleased mouseReleased))
        {
            Refresh(KeyboardSeat, _index.Of(mouseReleased.Button));
        }
        else if (e.TryGetValue(out GamepadButtonPressed buttonPressed))
        {
            MarkAnyPressed(buttonPressed.Seat);
            Refresh(buttonPressed.Seat, _index.Of(buttonPressed.Button));
        }
        else if (e.TryGetValue(out GamepadButtonReleased buttonReleased))
        {
            Refresh(buttonReleased.Seat, _index.Of(buttonReleased.Button));
        }
        else if (e.TryGetValue(out GamepadAxisMoved moved))
        {
            MoveStick(moved.Seat, moved.Axis);
        }
        else if (e is MouseWheelScrolled)
        {
            Turn(_reader.Notches);
        }
        else if (e.TryGetValue(out GamepadDisconnected disconnected))
        {
            Refresh(disconnected.Seat, AllActions);
        }
    }

    internal float AxisValue(int slot, int action) => _reader.AxisValue(slot, action);

    internal void BeginFrame(float seconds) => _ = _frame.Begin(seconds);

    internal void BeginStep(float seconds)
    {
        _inStep = true;
        _ = _step.Begin(seconds);
    }

    internal ReadOnlySpan<InputBinding> BindingsOf(int action) => _bindings[action];

    internal void EndFrame() => _ = _frame.End();

    internal void EndStep()
    {
        _inStep = false;
        _ = _step.End();
    }

    internal void ForgetPresses()
    {
        _frame.ForgetPresses();
        _step.ForgetPresses();
    }

    internal void GiveKeyboardTo(int seat)
    {
        _reader.KeyboardSeat = seat;
        Settle();
    }

    internal float HeldFor(int slot, int action)
        => IsDown(slot, action) || WasReleased(slot, action) ? Changes.HeldFor(slot, action) : 0f;

    internal bool IsDown(int slot, int action) => (_down[slot] & MaskOf(action)) != 0;

    internal InputActionKind KindOf(int action) => _kinds[action];

    internal string NameOf(int action) => _names[action];

    internal void Rebind(int action, ReadOnlySpan<InputBinding> bindings)
    {
        InputBinding.ThrowUnlessTheyFit(_kinds[action], bindings);

        _bindings[action] = bindings.ToArray();
        Settle();
    }

    internal void ResetBindings(int action)
    {
        _bindings[action] = _started[action];
        Settle();
    }

    internal void StartWith(int action, InputBinding[] bindings)
    {
        _bindings[action] = bindings;
        _started[action] = bindings;
        Settle();
    }

    internal Vector2 StickValue(int slot, int action) => _reader.StickValue(slot, action);

    internal void ThrowUnlessKind(int action, InputActionKind kind)
    {
        if (Count == 0)
            throw new InvalidOperationException("The game declares no input actions. Mark an enum of the game with [InputActions], one value per action.");

        if ((uint)action >= (uint)Count)
            throw new InvalidOperationException($"The game declares {Count} input actions, so there is no action {action}. Build the game again so the actions match their enum.");

        if (_kinds[action] != kind)
            throw new InvalidOperationException($"The input action {_names[action]} is a {_kinds[action].ToString().ToLowerInvariant()}, not a {kind.ToString().ToLowerInvariant()}. Build the game again so the actions match their enum.");
    }

    internal bool WasPressed(int slot, int action) => Changes.WasPressed(slot, MaskOf(action));

    internal bool WasReleased(int slot, int action) => Changes.WasReleased(slot, MaskOf(action));

    private void MarkAnyPressed(int seat)
    {
        if ((uint)seat >= InputSlots.Seats)
            return;

        _frame.MarkAnyPressed(seat);
        _step.MarkAnyPressed(seat);
    }

    private void Refresh(int seat, ulong actions)
    {
        if (actions == 0 || (uint)seat >= InputSlots.Seats)
            return;

        RefreshSlot(InputSlots.Everyone, actions);
        RefreshSlot(seat, actions);
    }

    private void RefreshSlot(int slot, ulong actions)
    {
        ulong before = _down[slot];
        ulong after = (before & ~actions) | DownIn(slot, actions);

        _down[slot] = after;
        Press(slot, after & ~before);
        Release(slot, before & ~after);
    }

    private ulong DownIn(int slot, ulong actions)
    {
        ulong down = 0;

        for (; actions != 0; actions &= actions - 1)
        {
            int action = BitOperations.TrailingZeroCount(actions);

            if (_kinds[action] == InputActionKind.Button && _reader.IsHeld(slot, action))
                down |= MaskOf(action);
        }

        return down;
    }

    private void Press(int slot, ulong pressed)
    {
        _frame.Press(slot, pressed);
        _step.Press(slot, pressed);
    }

    private void Release(int slot, ulong released)
    {
        _frame.Release(slot, released);
        _step.Release(slot, released);
    }

    private void MoveStick(int seat, GamepadAxis axis)
    {
        if ((uint)seat >= InputSlots.Seats || axis is GamepadAxis.LeftTrigger or GamepadAxis.RightTrigger)
            return;

        _frame.MarkChanged();
        _step.MarkChanged();
    }

    private void Turn(int notches)
    {
        if (notches == 0)
            return;

        ulong actions = _index.Of(notches > 0 ? MouseWheel.Up : MouseWheel.Down);

        Tap(InputSlots.Everyone, actions);
        Tap(KeyboardSeat, actions);
    }

    private void Tap(int slot, ulong actions)
    {
        ulong tapped = actions & ~_down[slot];

        Press(slot, tapped);
        Release(slot, tapped);
    }

    private void Settle()
    {
        _index.Rebuild(_bindings);

        for (int slot = 0; slot < InputSlots.Count; slot++)
        {
            ulong before = _down[slot];
            ulong after = DownIn(slot, AllActions);

            _down[slot] = after;

            _frame.Start(slot, after & ~before);
            _step.Start(slot, after & ~before);

            Release(slot, before & ~after);
        }
    }

    private static ulong MaskOf(int action) => 1UL << action;
}
