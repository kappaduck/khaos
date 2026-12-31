// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Numerics;

namespace KappaDuck.Khaos.Input.Actions;

internal sealed class InputActionReader(InputBinding[][] bindings, Keyboard keyboard, Mouse mouse, GamepadSeats gamepads)
{
    internal int KeyboardSeat { get; set; }

    internal int Notches => mouse.LastNotches;

    internal float AxisValue(int slot, int action)
    {
        float strongest = 0f;

        foreach (InputBinding binding in bindings[action])
        {
            for (int seat = FirstSeatOf(slot); seat <= LastSeatOf(slot); seat++)
            {
                float value = AxisOf(binding, seat);

                if (MathF.Abs(value) > MathF.Abs(strongest))
                    strongest = value;
            }
        }

        return strongest;
    }

    internal bool IsHeld(int slot, int action)
    {
        foreach (InputBinding binding in bindings[action])
        {
            for (int seat = FirstSeatOf(slot); seat <= LastSeatOf(slot); seat++)
            {
                if (IsHeld(binding, seat))
                    return true;
            }
        }

        return false;
    }

    internal Vector2 StickOf(int seat, GamepadStick stick) => stick == GamepadStick.Left ? gamepads[seat].LeftStick : gamepads[seat].RightStick;

    internal Vector2 StickValue(int slot, int action)
    {
        Vector2 strongest = Vector2.Zero;

        foreach (ref readonly InputBinding binding in bindings[action].AsSpan())
        {
            if (binding.Kind == InputBindingKind.FourKeys)
            {
                strongest = ReadsKeyboard(slot) ? Stronger(strongest, DirectionOf(binding.FourKeys)) : strongest;
                continue;
            }

            for (int seat = FirstSeatOf(slot); seat <= LastSeatOf(slot); seat++)
                strongest = Stronger(strongest, StickOf(in binding, gamepads[seat]));
        }

        return strongest;
    }

    private float AxisOf(InputBinding binding, int seat)
    {
        Gamepad gamepad = gamepads[seat];
        bool hasKeyboard = seat == KeyboardSeat;

        return binding.Kind switch
        {
            InputBindingKind.Key => hasKeyboard && keyboard.IsDown(binding.Key) ? 1f : 0f,
            InputBindingKind.TwoKeys => hasKeyboard ? Direction(keyboard.IsDown(binding.TwoKeys.Negative), keyboard.IsDown(binding.TwoKeys.Positive)) : 0f,
            InputBindingKind.GamepadButton => gamepad.IsDown(binding.Button) ? 1f : 0f,
            InputBindingKind.TwoButtons => Direction(gamepad.IsDown(binding.TwoButtons.Negative), gamepad.IsDown(binding.TwoButtons.Positive)),
            InputBindingKind.GamepadAxis => ValueOf(gamepad, binding.Axis),
            InputBindingKind.None or InputBindingKind.MouseButton or InputBindingKind.MouseWheel or InputBindingKind.GamepadStick or InputBindingKind.FourKeys or InputBindingKind.FourButtons => 0f,
            _ => 0f
        };
    }

    private bool IsHeld(InputBinding binding, int seat) => binding.Kind switch
    {
        InputBindingKind.Key => seat == KeyboardSeat && keyboard.IsDown(binding.Key),
        InputBindingKind.MouseButton => seat == KeyboardSeat && mouse.IsDown(binding.MouseButton),
        InputBindingKind.GamepadButton => gamepads[seat].IsDown(binding.Button),
        InputBindingKind.None or InputBindingKind.MouseWheel or InputBindingKind.GamepadAxis or InputBindingKind.GamepadStick or InputBindingKind.TwoKeys or InputBindingKind.FourKeys or InputBindingKind.TwoButtons or InputBindingKind.FourButtons => false,
        _ => false
    };

    private bool ReadsKeyboard(int slot) => slot == InputSlots.Everyone || slot == KeyboardSeat;

    private Vector2 DirectionOf((Scancode Left, Scancode Right, Scancode Up, Scancode Down) keys)
        => Normalized(Direction(keyboard.IsDown(keys.Left), keyboard.IsDown(keys.Right)), Direction(keyboard.IsDown(keys.Up), keyboard.IsDown(keys.Down)));

    private static int FirstSeatOf(int slot) => slot == InputSlots.Everyone ? 0 : slot;

    private static int LastSeatOf(int slot) => slot == InputSlots.Everyone ? InputSlots.Seats - 1 : slot;

    private static float Direction(bool negative, bool positive) => (positive ? 1f : 0f) - (negative ? 1f : 0f);

    private static float ValueOf(Gamepad gamepad, GamepadAxis axis) => axis switch
    {
        GamepadAxis.LeftX => gamepad.LeftStick.X,
        GamepadAxis.LeftY => gamepad.LeftStick.Y,
        GamepadAxis.RightX => gamepad.RightStick.X,
        GamepadAxis.RightY => gamepad.RightStick.Y,
        GamepadAxis.LeftTrigger => gamepad.LeftTrigger,
        GamepadAxis.RightTrigger => gamepad.RightTrigger,
        _ => 0f
    };

    private static Vector2 Stronger(Vector2 strongest, Vector2 value) => value.LengthSquared() > strongest.LengthSquared() ? value : strongest;

    private static Vector2 StickOf(in InputBinding binding, Gamepad gamepad) => binding.Kind switch
    {
        InputBindingKind.FourButtons => DirectionOf(gamepad, binding.FourButtons),
        InputBindingKind.GamepadStick => binding.Stick == GamepadStick.Right ? gamepad.RightStick : gamepad.LeftStick,
        InputBindingKind.None or InputBindingKind.Key or InputBindingKind.MouseButton or InputBindingKind.MouseWheel or InputBindingKind.GamepadButton or InputBindingKind.GamepadAxis or InputBindingKind.TwoKeys or InputBindingKind.TwoButtons or InputBindingKind.FourKeys => Vector2.Zero,
        _ => Vector2.Zero
    };

    private static Vector2 DirectionOf(Gamepad gamepad, (GamepadButton Left, GamepadButton Right, GamepadButton Up, GamepadButton Down) buttons)
        => Normalized(Direction(gamepad.IsDown(buttons.Left), gamepad.IsDown(buttons.Right)), Direction(gamepad.IsDown(buttons.Up), gamepad.IsDown(buttons.Down)));

    private static Vector2 Normalized(float x, float y)
    {
        Vector2 direction = new(x, y);

        return x != 0f && y != 0f ? Vector2.Normalize(direction) : direction;
    }
}
