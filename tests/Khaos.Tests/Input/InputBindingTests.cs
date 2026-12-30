// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputBindingTests
{
    [Test]
    public async Task ToStringShouldNameAKey()
    {
        InputBinding binding = Scancode.Space;

        string text = binding.ToString();

        await text.Should().BeEqualTo("Key.Space");
    }

    [Test]
    public async Task ToStringShouldNameAButtonOfTheMouse()
    {
        InputBinding binding = MouseButton.Left;

        string text = binding.ToString();

        await text.Should().BeEqualTo("Mouse.Left");
    }

    [Test]
    public async Task ToStringShouldNameAButtonOfAGamepad()
    {
        InputBinding binding = GamepadButton.South;

        string text = binding.ToString();

        await text.Should().BeEqualTo("Gamepad.South");
    }

    [Test]
    public async Task ToStringShouldNameAnAxisOfAGamepad()
    {
        InputBinding binding = GamepadAxis.RightTrigger;

        string text = binding.ToString();

        await text.Should().BeEqualTo("Axis.RightTrigger");
    }

    [Test]
    public async Task ToStringShouldNameAStickOfAGamepad()
    {
        InputBinding binding = GamepadStick.Left;

        string text = binding.ToString();

        await text.Should().BeEqualTo("Stick.Left");
    }

    [Test]
    public async Task ToStringShouldNameTwoKeysInTheirOrder()
    {
        InputBinding binding = InputBinding.Keys(Scancode.A, Scancode.D);

        string text = binding.ToString();

        await text.Should().BeEqualTo("Key.A Key.D");
    }

    [Test]
    public async Task ToStringShouldNameFourKeysInTheirOrder()
    {
        InputBinding binding = InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S);

        string text = binding.ToString();

        await text.Should().BeEqualTo("Key.A Key.D Key.W Key.S");
    }

    [Test]
    public async Task ToStringShouldNameTwoButtonsInTheirOrder()
    {
        InputBinding binding = InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight);

        string text = binding.ToString();

        await text.Should().BeEqualTo("Gamepad.DPadLeft Gamepad.DPadRight");
    }

    [Test]
    public async Task ToStringShouldNameFourButtonsInTheirOrder()
    {
        InputBinding binding = InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight, GamepadButton.DPadUp, GamepadButton.DPadDown);

        string text = binding.ToString();

        await text.Should().BeEqualTo("Gamepad.DPadLeft Gamepad.DPadRight Gamepad.DPadUp Gamepad.DPadDown");
    }

    [Test]
    public async Task EqualsShouldBeTrueForTheSameKey()
    {
        InputBinding first = Scancode.Space;
        InputBinding second = Scancode.Space;

        bool equal = first.Equals(second);

        await equal.Should().BeTrue();
    }

    [Test]
    public async Task EqualsShouldBeFalseForAKeyAndAButtonWithTheSameValue()
    {
        InputBinding key = (Scancode)1;
        InputBinding button = MouseButton.Left;

        bool equal = key.Equals(button);

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task EqualsShouldBeFalseForTheSameKeysInAnotherOrder()
    {
        InputBinding first = InputBinding.Keys(Scancode.A, Scancode.D);
        InputBinding second = InputBinding.Keys(Scancode.D, Scancode.A);

        bool equal = first.Equals(second);

        await equal.Should().BeFalse();
    }

    [Test]
    public async Task TryParseShouldReturnTrueForAKey()
    {
        bool read = InputBinding.TryParse("Key.Space", out _);

        await read.Should().BeTrue();
    }

    [Test]
    public async Task TryParseShouldReadAKey()
    {
        _ = InputBinding.TryParse("Key.Space", out InputBinding binding);

        await binding.Should().BeEqualTo((InputBinding)Scancode.Space);
    }

    [Test]
    public async Task TryParseShouldIgnoreCase()
    {
        _ = InputBinding.TryParse("key.space", out InputBinding binding);

        await binding.Should().BeEqualTo((InputBinding)Scancode.Space);
    }

    [Test]
    public async Task TryParseShouldReadAButtonOfTheMouse()
    {
        _ = InputBinding.TryParse("Mouse.Right", out InputBinding binding);

        await binding.Should().BeEqualTo((InputBinding)MouseButton.Right);
    }

    [Test]
    public async Task TryParseShouldReadAButtonOfAGamepad()
    {
        _ = InputBinding.TryParse("Gamepad.LeftStick", out InputBinding binding);

        await binding.Should().BeEqualTo((InputBinding)GamepadButton.LeftStick);
    }

    [Test]
    public async Task TryParseShouldReadAnAxisOfAGamepad()
    {
        _ = InputBinding.TryParse("Axis.LeftTrigger", out InputBinding binding);

        await binding.Should().BeEqualTo((InputBinding)GamepadAxis.LeftTrigger);
    }

    [Test]
    public async Task TryParseShouldReadAStickOfAGamepad()
    {
        _ = InputBinding.TryParse("Stick.Right", out InputBinding binding);

        await binding.Should().BeEqualTo((InputBinding)GamepadStick.Right);
    }

    [Test]
    public async Task TryParseShouldReadTwoKeys()
    {
        _ = InputBinding.TryParse("Key.Left Key.Right", out InputBinding binding);

        await binding.Should().BeEqualTo(InputBinding.Keys(Scancode.Left, Scancode.Right));
    }

    [Test]
    public async Task TryParseShouldReadTwoButtons()
    {
        _ = InputBinding.TryParse("Gamepad.DPadLeft Gamepad.DPadRight", out InputBinding binding);

        await binding.Should().BeEqualTo(InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight));
    }

    [Test]
    public async Task TryParseShouldReadFourButtons()
    {
        InputBinding expected = InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight, GamepadButton.DPadUp, GamepadButton.DPadDown);

        _ = InputBinding.TryParse("Gamepad.DPadLeft Gamepad.DPadRight Gamepad.DPadUp Gamepad.DPadDown", out InputBinding binding);

        await binding.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task TryParseShouldReadWhatToStringWrites()
    {
        InputBinding written = InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S);

        _ = InputBinding.TryParse(written.ToString(), out InputBinding binding);

        await binding.Should().BeEqualTo(written);
    }

    [Test]
    public async Task TryParseShouldSkipTheSpacesAroundTheKeys()
    {
        _ = InputBinding.TryParse("  Key.Left   Key.Right ", out InputBinding binding);

        await binding.Should().BeEqualTo(InputBinding.Keys(Scancode.Left, Scancode.Right));
    }

    [Test]
    [Arguments("")]
    [Arguments("Space")]
    [Arguments("Key.")]
    [Arguments("Key.Spacebar")]
    [Arguments("Key.44")]
    [Arguments("Key.A,D")]
    [Arguments("Pad.South")]
    [Arguments("Key.A Key.D Key.W")]
    [Arguments("Key.A Gamepad.South")]
    [Arguments("Mouse.Left Mouse.Right")]
    [Arguments("Stick.Left Stick.Right")]
    [Arguments("Axis.LeftX Axis.LeftY")]
    [Arguments("Key.A Key.B Key.C Key.D Key.E")]
    public async Task TryParseShouldRefuseWhatIsNotABinding(string text)
    {
        bool read = InputBinding.TryParse(text, out _);

        await read.Should().BeFalse();
    }

    [Test]
    public async Task ToStringShouldNameTheWheel()
    {
        InputBinding binding = MouseWheel.Up;

        string text = binding.ToString();

        await text.Should().BeEqualTo("Wheel.Up");
    }

    [Test]
    public async Task ToStringShouldBeEmptyForAnEmptyBinding()
    {
        string text = default(InputBinding).ToString();

        await text.Should().BeEmpty();
    }

    [Test]
    public async Task TryParseShouldReadTheWheel()
    {
        bool parsed = InputBinding.TryParse("Wheel.Down", out InputBinding binding);

        await (parsed, binding).Should().BeEqualTo((true, (InputBinding)MouseWheel.Down));
    }
}
