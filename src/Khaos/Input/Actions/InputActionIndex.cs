// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Input.Actions;

internal sealed class InputActionIndex
{
    private const int GamepadButtons = 32;
    private const int Keys = 512;
    private const int MouseButtons = 8;
    private const int Sticks = 2;
    private const int WheelWays = 2;

    private readonly ulong[] _byGamepadButton = new ulong[GamepadButtons];
    private readonly ulong[] _byKey = new ulong[Keys];
    private readonly ulong[] _byMouseButton = new ulong[MouseButtons];
    private readonly ulong[] _byStick = new ulong[Sticks];
    private readonly ulong[] _byWheel = new ulong[WheelWays];

    internal ulong OfBothSticks => _byStick[(int)GamepadStick.Left] & _byStick[(int)GamepadStick.Right];

    internal ulong Of(GamepadButton button) => ActionsOf(_byGamepadButton, (int)button);

    internal ulong Of(GamepadStick stick) => ActionsOf(_byStick, (int)stick);

    internal ulong Of(MouseButton button) => ActionsOf(_byMouseButton, (int)button);

    internal ulong Of(MouseWheel wheel) => ActionsOf(_byWheel, (int)wheel);

    internal ulong Of(Scancode key) => ActionsOf(_byKey, (int)key);

    internal void Rebuild(ReadOnlySpan<InputBinding[]> bindings)
    {
        Array.Clear(_byGamepadButton);
        Array.Clear(_byKey);
        Array.Clear(_byMouseButton);
        Array.Clear(_byStick);
        Array.Clear(_byWheel);

        for (int action = 0; action < bindings.Length; action++)
        {
            foreach (InputBinding binding in bindings[action])
                Add(binding, 1UL << action);
        }
    }

    private void Add(InputBinding binding, ulong action)
    {
        if (binding.Kind == InputBindingKind.Key)
        {
            Mark(_byKey, (int)binding.Key, action);
        }
        else if (binding.Kind == InputBindingKind.MouseButton)
        {
            Mark(_byMouseButton, (int)binding.MouseButton, action);
        }
        else if (binding.Kind == InputBindingKind.GamepadButton)
        {
            Mark(_byGamepadButton, (int)binding.Button, action);
        }
        else if (binding.Kind == InputBindingKind.MouseWheel)
        {
            Mark(_byWheel, (int)binding.Wheel, action);
        }
        else if (binding.Kind == InputBindingKind.GamepadStick)
        {
            Mark(_byStick, (int)binding.Stick, action);
        }
        else if (binding.Kind == InputBindingKind.FourKeys)
        {
            Mark(_byKey, (int)binding.FourKeys.Left, action);
            Mark(_byKey, (int)binding.FourKeys.Right, action);
            Mark(_byKey, (int)binding.FourKeys.Up, action);
            Mark(_byKey, (int)binding.FourKeys.Down, action);
        }
        else if (binding.Kind == InputBindingKind.FourButtons)
        {
            Mark(_byGamepadButton, (int)binding.FourButtons.Left, action);
            Mark(_byGamepadButton, (int)binding.FourButtons.Right, action);
            Mark(_byGamepadButton, (int)binding.FourButtons.Up, action);
            Mark(_byGamepadButton, (int)binding.FourButtons.Down, action);
        }

        static void Mark(ulong[] map, int code, ulong action)
        {
            if ((uint)code < (uint)map.Length)
                map[code] |= action;
        }
    }

    private static ulong ActionsOf(ulong[] map, int code) => (uint)code < (uint)map.Length ? map[code] : 0;
}
