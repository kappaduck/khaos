// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Tests.Fixtures;

internal static class InputActionSources
{
    internal const string Controls = """
        using KappaDuck.Khaos.Input;

        namespace Meadow;

        [InputActions]
        public enum Controls
        {
            [Button(Scancode.Space, GamepadButton.South)]
            Jump,

            [Axis(Scancode.A, Scancode.D)]
            [Axis(GamepadAxis.LeftX)]
            Steer,

            [Stick(Scancode.A, Scancode.D, Scancode.W, Scancode.S)]
            [Stick(GamepadStick.Left)]
            Move,

            [Button]
            Pause
        }
        """;

    internal const string Framework = """
        using System;
        using System.Diagnostics;
        using System.Numerics;

        namespace KappaDuck.Khaos.Input;

        public enum Scancode { Unknown = 0, A = 4, D = 7, S = 22, W = 26, Space = 44, Up = 82 }

        public enum MouseButton { Left = 1, Right = 3 }

        public enum MouseWheel { Up = 0, Down = 1 }

        public enum GamepadButton { South = 0, East = 1, DPadUp = 11, DPadDown = 12, DPadLeft = 13, DPadRight = 14 }

        public enum GamepadAxis { LeftX = 0, LeftY = 1, RightTrigger = 5 }

        public enum GamepadStick { Left = 0, Right = 1 }

        [AttributeUsage(AttributeTargets.Enum, Inherited = false)]
        [Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
        public sealed class InputActionsAttribute : Attribute;

        [AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
        [Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
        public sealed class ButtonAttribute : Attribute
        {
            public ButtonAttribute() { }
            public ButtonAttribute(Scancode key) { }
            public ButtonAttribute(MouseButton button) { }
            public ButtonAttribute(MouseWheel wheel) { }
            public ButtonAttribute(GamepadButton button) { }
            public ButtonAttribute(Scancode key, GamepadButton button) { }
            public ButtonAttribute(Scancode first, Scancode second) { }
            public ButtonAttribute(Scancode first, Scancode second, GamepadButton button) { }
            public ButtonAttribute(MouseButton mouse, GamepadButton button) { }
        }

        [AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
        [Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
        public sealed class AxisAttribute : Attribute
        {
            public AxisAttribute() { }
            public AxisAttribute(Scancode key) { }
            public AxisAttribute(Scancode negative, Scancode positive) { }
            public AxisAttribute(GamepadButton button) { }
            public AxisAttribute(GamepadButton negative, GamepadButton positive) { }
            public AxisAttribute(GamepadAxis axis) { }
        }

        [AttributeUsage(AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
        [Conditional("KHAOS_INPUT_ACTIONS_METADATA")]
        public sealed class StickAttribute : Attribute
        {
            public StickAttribute() { }
            public StickAttribute(Scancode left, Scancode right, Scancode up, Scancode down) { }
            public StickAttribute(GamepadButton left, GamepadButton right, GamepadButton up, GamepadButton down) { }
            public StickAttribute(GamepadStick stick) { }
        }

        public readonly struct InputBinding
        {
            public static InputBinding Buttons(GamepadButton negative, GamepadButton positive) => default;
            public static InputBinding Buttons(GamepadButton left, GamepadButton right, GamepadButton up, GamepadButton down) => default;
            public static InputBinding Keys(Scancode negative, Scancode positive) => default;
            public static InputBinding Keys(Scancode left, Scancode right, Scancode up, Scancode down) => default;
            public static implicit operator InputBinding(Scancode key) => default;
            public static implicit operator InputBinding(MouseButton button) => default;
            public static implicit operator InputBinding(MouseWheel wheel) => default;
            public static implicit operator InputBinding(GamepadButton button) => default;
            public static implicit operator InputBinding(GamepadAxis axis) => default;
            public static implicit operator InputBinding(GamepadStick stick) => default;
        }

        public readonly struct InputActionDefinition
        {
            public static InputActionDefinition Axis(string name, params ReadOnlySpan<InputBinding> bindings) => default;
            public static InputActionDefinition Button(string name, params ReadOnlySpan<InputBinding> bindings) => default;
            public static InputActionDefinition Stick(string name, params ReadOnlySpan<InputBinding> bindings) => default;
        }

        [AttributeUsage(AttributeTargets.Assembly, Inherited = false)]
        public abstract class InputActionSetAttribute : Attribute
        {
            public abstract InputActionDefinition[] CreateActions();
        }

        public readonly struct InputButton
        {
            public bool IsDown => false;
            public bool WasPressed => false;
        }

        public readonly struct InputAxis
        {
            public float Value => 0f;
        }

        public readonly struct InputStick
        {
            public Vector2 Value => Vector2.Zero;
        }

        public sealed class InputActions
        {
            public InputAxis Axis(int action) => default;
            public InputButton Button(int action) => default;
            public InputStick Stick(int action) => default;
        }
        """;
}
