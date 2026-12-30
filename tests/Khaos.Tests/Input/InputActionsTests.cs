// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputActionsTests
{
    private readonly TestInput _input = new();

    [Test]
    public async Task ButtonShouldRefuseAnActionThatIsAStick()
    {
        InputActions actions = _input.Everyone;

        await Assert.That(() => actions.Button(TestInput.Move))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task AxisShouldRefuseAnActionThatIsAButton()
    {
        InputActions actions = _input.Everyone;

        await Assert.That(() => actions.Axis(TestInput.Jump))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task StickShouldRefuseAnActionThatIsAnAxis()
    {
        InputActions actions = _input.Everyone;

        await Assert.That(() => actions.Stick(TestInput.Turn))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task ButtonShouldRefuseAnActionThatDoesNotExist()
    {
        InputActions actions = _input.Everyone;

        await Assert.That(() => actions.Button(4))
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task ButtonShouldSayWhenTheGameDeclaresNoActions()
    {
        InputActions actions = new InputActionTable([], new Keyboard(), new Mouse(), new GamepadSeats()).Everyone;

        await Assert.That(() => actions.Button(0))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game declares no input actions. Mark an enum of the game with [InputActions], one value per action.");
    }
}
