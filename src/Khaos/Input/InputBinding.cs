// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// What drives an input action: a key, a button of the mouse or of a gamepad, an axis or a stick of a gamepad, or a few
/// keys or buttons read together as a direction.
/// </summary>
/// <remarks>
/// A key, a button, an axis and a stick turn into a binding by themselves. Use <see cref="Keys(Scancode, Scancode)"/>
/// and <see cref="Buttons(GamepadButton, GamepadButton)"/> for a direction made of keys or buttons.
/// </remarks>
public readonly record struct InputBinding
{
    private const char Separator = ' ';

    private readonly int _first;
    private readonly int _second;
    private readonly int _third;
    private readonly int _fourth;

    private InputBinding(InputBindingKind kind, int first, int second = 0, int third = 0, int fourth = 0)
    {
        Kind = kind;
        _first = first;
        _second = second;
        _third = third;
        _fourth = fourth;
    }

    internal GamepadAxis Axis => (GamepadAxis)_first;

    internal GamepadButton Button => (GamepadButton)_first;

    internal (GamepadButton Left, GamepadButton Right, GamepadButton Up, GamepadButton Down) FourButtons
        => ((GamepadButton)_first, (GamepadButton)_second, (GamepadButton)_third, (GamepadButton)_fourth);

    internal (Scancode Left, Scancode Right, Scancode Up, Scancode Down) FourKeys
        => ((Scancode)_first, (Scancode)_second, (Scancode)_third, (Scancode)_fourth);

    internal Scancode Key => (Scancode)_first;

    internal InputBindingKind Kind { get; }

    internal MouseButton MouseButton => (MouseButton)_first;

    internal GamepadStick Stick => (GamepadStick)_first;

    internal (GamepadButton Negative, GamepadButton Positive) TwoButtons => ((GamepadButton)_first, (GamepadButton)_second);

    internal (Scancode Negative, Scancode Positive) TwoKeys => ((Scancode)_first, (Scancode)_second);

    internal MouseWheel Wheel => (MouseWheel)_first;

    /// <summary>
    /// Turns a key into a binding.
    /// </summary>
    /// <param name="key">The key.</param>
    public static implicit operator InputBinding(Scancode key) => new(InputBindingKind.Key, (int)key);

    /// <summary>
    /// Turns a button of the mouse into a binding.
    /// </summary>
    /// <param name="button">The button of the mouse.</param>
    public static implicit operator InputBinding(MouseButton button) => new(InputBindingKind.MouseButton, (int)button);

    /// <summary>
    /// Turns a notch of the wheel of the mouse into a binding.
    /// </summary>
    /// <param name="wheel">The way the wheel turns.</param>
    public static implicit operator InputBinding(MouseWheel wheel) => new(InputBindingKind.MouseWheel, (int)wheel);

    /// <summary>
    /// Turns a button of a gamepad into a binding.
    /// </summary>
    /// <param name="button">The button of the gamepad.</param>
    public static implicit operator InputBinding(GamepadButton button) => new(InputBindingKind.GamepadButton, (int)button);

    /// <summary>
    /// Turns an axis of a gamepad, a stick direction or a trigger, into a binding.
    /// </summary>
    /// <param name="axis">The axis of the gamepad.</param>
    public static implicit operator InputBinding(GamepadAxis axis) => new(InputBindingKind.GamepadAxis, (int)axis);

    /// <summary>
    /// Turns a stick of a gamepad into a binding.
    /// </summary>
    /// <param name="stick">The stick of the gamepad.</param>
    public static implicit operator InputBinding(GamepadStick stick) => new(InputBindingKind.GamepadStick, (int)stick);

    /// <summary>
    /// Makes a binding from two buttons of a gamepad, for an axis: the first one pushes it to -1, the second one to 1.
    /// </summary>
    /// <param name="negative">The button that pushes the axis to -1, such as <see cref="GamepadButton.DPadLeft"/>.</param>
    /// <param name="positive">The button that pushes the axis to 1, such as <see cref="GamepadButton.DPadRight"/>.</param>
    /// <returns>The binding of the two buttons.</returns>
    public static InputBinding Buttons(GamepadButton negative, GamepadButton positive)
        => new(InputBindingKind.TwoButtons, (int)negative, (int)positive);

    /// <summary>
    /// Makes a binding from four buttons of a gamepad, for a stick, such as the directional pad.
    /// </summary>
    /// <param name="left">The button that points left.</param>
    /// <param name="right">The button that points right.</param>
    /// <param name="up">The button that points up.</param>
    /// <param name="down">The button that points down.</param>
    /// <returns>The binding of the four buttons.</returns>
    public static InputBinding Buttons(GamepadButton left, GamepadButton right, GamepadButton up, GamepadButton down)
        => new(InputBindingKind.FourButtons, (int)left, (int)right, (int)up, (int)down);

    /// <summary>
    /// Makes a binding from two keys, for an axis: the first one pushes it to -1, the second one to 1.
    /// </summary>
    /// <param name="negative">The key that pushes the axis to -1, such as <see cref="Scancode.A"/>.</param>
    /// <param name="positive">The key that pushes the axis to 1, such as <see cref="Scancode.D"/>.</param>
    /// <returns>The binding of the two keys.</returns>
    public static InputBinding Keys(Scancode negative, Scancode positive)
        => new(InputBindingKind.TwoKeys, (int)negative, (int)positive);

    /// <summary>
    /// Makes a binding from four keys, for a stick, such as W, A, S and D.
    /// </summary>
    /// <param name="left">The key that points left.</param>
    /// <param name="right">The key that points right.</param>
    /// <param name="up">The key that points up.</param>
    /// <param name="down">The key that points down.</param>
    /// <returns>The binding of the four keys.</returns>
    public static InputBinding Keys(Scancode left, Scancode right, Scancode up, Scancode down)
        => new(InputBindingKind.FourKeys, (int)left, (int)right, (int)up, (int)down);

    /// <summary>
    /// Reads a binding spelled as the settings spell it, such as <c>Key.Space</c>, <c>Mouse.Left</c>, <c>Wheel.Up</c>,
    /// <c>Gamepad.South</c>, <c>Axis.RightTrigger</c>, <c>Stick.Left</c>, or two or four keys or gamepad buttons
    /// separated by spaces. Upper and lower case do not matter.
    /// </summary>
    /// <param name="text">The binding to read.</param>
    /// <param name="binding">The binding, when the text holds one.</param>
    /// <returns><see langword="true"/> when the text is a binding.</returns>
    public static bool TryParse(ReadOnlySpan<char> text, out InputBinding binding)
    {
        binding = default;

        Span<Range> parts = stackalloc Range[5];
        int count = text.Split(parts, Separator, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (count == 1)
            return TryParseOne(text[parts[0]], out binding);

        if (count is not (2 or 4))
            return false;

        Span<int> codes = stackalloc int[4];
        InputBindingKind single = InputBindingKind.None;

        for (int i = 0; i < count; i++)
        {
            if (!TryParseOne(text[parts[i]], out InputBinding part) || part.Kind is not (InputBindingKind.Key or InputBindingKind.GamepadButton))
                return false;

            if (single != InputBindingKind.None && part.Kind != single)
                return false;

            single = part.Kind;
            codes[i] = part._first;
        }

        binding = (single, count) switch
        {
            (InputBindingKind.Key, 2) => new InputBinding(InputBindingKind.TwoKeys, codes[0], codes[1]),
            (InputBindingKind.Key, _) => new InputBinding(InputBindingKind.FourKeys, codes[0], codes[1], codes[2], codes[3]),
            (_, 2) => new InputBinding(InputBindingKind.TwoButtons, codes[0], codes[1]),
            _ => new InputBinding(InputBindingKind.FourButtons, codes[0], codes[1], codes[2], codes[3])
        };

        return true;
    }

    /// <summary>
    /// Writes the binding the way the settings spell it, such as <c>Key.Space</c>, <c>Gamepad.South</c> or
    /// <c>Key.A Key.D Key.W Key.S</c>.
    /// </summary>
    /// <returns>The binding, as the settings spell it.</returns>
    public override string ToString()
    {
        return Kind switch
        {
            InputBindingKind.Key => Name("Key.", (Scancode)_first),
            InputBindingKind.MouseButton => Name("Mouse.", (MouseButton)_first),
            InputBindingKind.MouseWheel => Name("Wheel.", (MouseWheel)_first),
            InputBindingKind.GamepadButton => Name("Gamepad.", (GamepadButton)_first),
            InputBindingKind.GamepadAxis => Name("Axis.", (GamepadAxis)_first),
            InputBindingKind.GamepadStick => Name("Stick.", (GamepadStick)_first),
            InputBindingKind.TwoKeys => string.Join(Separator, Name("Key.", (Scancode)_first), Name("Key.", (Scancode)_second)),
            InputBindingKind.FourKeys => string.Join(Separator, Name("Key.", (Scancode)_first), Name("Key.", (Scancode)_second), Name("Key.", (Scancode)_third), Name("Key.", (Scancode)_fourth)),
            InputBindingKind.TwoButtons => string.Join(Separator, Name("Gamepad.", (GamepadButton)_first), Name("Gamepad.", (GamepadButton)_second)),
            InputBindingKind.FourButtons => string.Join(Separator, Name("Gamepad.", (GamepadButton)_first), Name("Gamepad.", (GamepadButton)_second), Name("Gamepad.", (GamepadButton)_third), Name("Gamepad.", (GamepadButton)_fourth)),
            InputBindingKind.None => string.Empty,
            _ => string.Empty
        };

        static string Name<TEnum>(string prefix, TEnum value) where TEnum : struct, Enum
            => $"{prefix}{value}";
    }

    internal static void ThrowUnlessTheyFit(InputActionKind kind, ReadOnlySpan<InputBinding> bindings)
    {
        foreach (InputBinding binding in bindings)
        {
            if (binding.Fits(kind))
                continue;

            string name = binding.Kind == InputBindingKind.None ? "An empty binding" : binding.ToString();
            throw new ArgumentException($"{name} cannot drive a {kind.ToString().ToLowerInvariant()} action.", nameof(bindings));
        }
    }

    internal bool Fits(InputActionKind kind) => kind switch
    {
        InputActionKind.Button => Kind is InputBindingKind.Key or InputBindingKind.MouseButton or InputBindingKind.MouseWheel or InputBindingKind.GamepadButton,
        InputActionKind.Axis => Kind is InputBindingKind.Key or InputBindingKind.GamepadButton or InputBindingKind.GamepadAxis or InputBindingKind.TwoKeys or InputBindingKind.TwoButtons,
        InputActionKind.Stick => Kind is InputBindingKind.GamepadStick or InputBindingKind.FourKeys or InputBindingKind.FourButtons,
        _ => false
    };

    private static bool TryParseOne(ReadOnlySpan<char> text, out InputBinding binding)
    {
        binding = default;

        int dot = text.IndexOf('.');

        if (dot <= 0)
            return false;

        ReadOnlySpan<char> device = text[..dot];
        ReadOnlySpan<char> name = text[(dot + 1)..];

        if (name.IsEmpty || !char.IsLetter(name[0]) || name.Contains(','))
            return false;

        if (device.Equals("Key", StringComparison.OrdinalIgnoreCase) && TryParseName(name, out Scancode key))
        {
            binding = key;
        }
        else if (device.Equals("Mouse", StringComparison.OrdinalIgnoreCase) && TryParseName(name, out MouseButton mouse))
        {
            binding = mouse;
        }
        else if (device.Equals("Wheel", StringComparison.OrdinalIgnoreCase) && TryParseName(name, out MouseWheel wheel))
        {
            binding = wheel;
        }
        else if (device.Equals("Gamepad", StringComparison.OrdinalIgnoreCase) && TryParseName(name, out GamepadButton button))
        {
            binding = button;
        }
        else if (device.Equals("Axis", StringComparison.OrdinalIgnoreCase) && TryParseName(name, out GamepadAxis axis))
        {
            binding = axis;
        }
        else if (device.Equals("Stick", StringComparison.OrdinalIgnoreCase) && TryParseName(name, out GamepadStick stick))
        {
            binding = stick;
        }
        else
        {
            return false;
        }

        return true;

        static bool TryParseName<TEnum>(ReadOnlySpan<char> name, out TEnum value) where TEnum : struct, Enum
            => Enum.TryParse(name, true, out value) && Enum.IsDefined(value);
    }
}
