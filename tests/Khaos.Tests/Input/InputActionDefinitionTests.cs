// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputActionDefinitionTests
{
    [Test]
    public async Task ButtonShouldAcceptAKeyAButtonOfTheMouseAndOneOfAGamepad()
    {
        InputActionDefinition jump = InputActionDefinition.Button("Jump", Scancode.Space, MouseButton.Left, GamepadButton.South);

        int count = jump.Bindings.Length;

        await count.Should().BeEqualTo(3);
    }

    [Test]
    public async Task ButtonShouldRefuseAStick()
    {
        await Assert.That(static () => InputActionDefinition.Button("Jump", GamepadStick.Left))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task AxisShouldRefuseFourKeys()
    {
        InputBinding keys = InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S);

        await Assert.That(() => InputActionDefinition.Axis("Turn", keys))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task StickShouldRefuseTwoKeys()
    {
        InputBinding keys = InputBinding.Keys(Scancode.A, Scancode.D);

        await Assert.That(() => InputActionDefinition.Stick("Move", keys))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task ButtonShouldRefuseAnEmptyName()
    {
        await Assert.That(static () => InputActionDefinition.Button(string.Empty))
                    .ThrowsExactly<ArgumentException>();
    }
}
