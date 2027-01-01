// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input.Actions;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// What drives an action, such as a key, a button or a stick.
/// </summary>
/// <remarks>
/// A single one becomes a binding by itself. Use <see cref="Keys(Scancode, Scancode)"/> and
/// <see cref="Buttons(GamepadButton, GamepadButton)"/> to put several of them together.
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
    /// Turns a notch of the wheel into a binding.
    /// </summary>
    /// <param name="wheel">The way that the wheel turns.</param>
    public static implicit operator InputBinding(MouseWheel wheel) => new(InputBindingKind.MouseWheel, (int)wheel);

    /// <summary>
    /// Turns a button of a gamepad into a binding.
    /// </summary>
    /// <param name="button">The button of the gamepad.</param>
    public static implicit operator InputBinding(GamepadButton button) => new(InputBindingKind.GamepadButton, (int)button);

    /// <summary>
    /// Turns a trigger, or one direction of a stick, into a binding.
    /// </summary>
    /// <param name="axis">The trigger, or the direction of the stick.</param>
    public static implicit operator InputBinding(GamepadAxis axis) => new(InputBindingKind.GamepadAxis, (int)axis);

    /// <summary>
    /// Turns a stick of a gamepad into a binding.
    /// </summary>
    /// <param name="stick">The stick of the gamepad.</param>
    public static implicit operator InputBinding(GamepadStick stick) => new(InputBindingKind.GamepadStick, (int)stick);

    /// <summary>
    /// Puts two buttons of a gamepad together, for an action that goes from -1 to 1.
    /// </summary>
    /// <param name="negative">The button that goes to -1.</param>
    /// <param name="positive">The button that goes to 1.</param>
    /// <returns>The binding of the two buttons.</returns>
    public static InputBinding Buttons(GamepadButton negative, GamepadButton positive)
        => new(InputBindingKind.TwoButtons, (int)negative, (int)positive);

    /// <summary>
    /// Puts four buttons of a gamepad together, for an action that is a direction.
    /// </summary>
    /// <param name="left">The button that goes left.</param>
    /// <param name="right">The button that goes right.</param>
    /// <param name="up">The button that goes up.</param>
    /// <param name="down">The button that goes down.</param>
    /// <returns>The binding of the four buttons.</returns>
    public static InputBinding Buttons(GamepadButton left, GamepadButton right, GamepadButton up, GamepadButton down)
        => new(InputBindingKind.FourButtons, (int)left, (int)right, (int)up, (int)down);

    /// <summary>
    /// Puts two keys together, for an action that goes from -1 to 1.
    /// </summary>
    /// <param name="negative">The key that goes to -1.</param>
    /// <param name="positive">The key that goes to 1.</param>
    /// <returns>The binding of the two keys.</returns>
    public static InputBinding Keys(Scancode negative, Scancode positive)
        => new(InputBindingKind.TwoKeys, (int)negative, (int)positive);

    /// <summary>
    /// Puts four keys together, for an action that is a direction, such as W, A, S and D.
    /// </summary>
    /// <param name="left">The key that goes left.</param>
    /// <param name="right">The key that goes right.</param>
    /// <param name="up">The key that goes up.</param>
    /// <param name="down">The key that goes down.</param>
    /// <returns>The binding of the four keys.</returns>
    public static InputBinding Keys(Scancode left, Scancode right, Scancode up, Scancode down)
        => new(InputBindingKind.FourKeys, (int)left, (int)right, (int)up, (int)down);

    /// <summary>
    /// Reads a binding from a text, such as <c>Key.Space</c> or <c>Gamepad.South</c>, as the settings write it.
    /// </summary>
    /// <remarks>
    /// It also reads <c>Mouse.Left</c>, <c>Wheel.Up</c>, <c>Axis.RightTrigger</c>, <c>Stick.Left</c>, and two or four
    /// keys or buttons with a space between them. Upper and lower case do not count.
    /// </remarks>
    /// <param name="text">The text to read.</param>
    /// <param name="binding">The binding, when the text is one.</param>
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
    /// Writes the binding as the settings do, such as <c>Key.Space</c>, or <c>Key.A Key.D</c> for two keys.
    /// </summary>
    /// <returns>The text of the binding.</returns>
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
