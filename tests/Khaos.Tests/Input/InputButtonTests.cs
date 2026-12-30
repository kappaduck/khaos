// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputButtonTests
{
    private readonly TestInput _input = new();

    private InputButton Jump => _input.Everyone.Button(TestInput.Jump);

    [Test]
    public async Task NameShouldBeTheNameOfTheAction()
    {
        string name = Jump.Name;

        await name.Should().BeEqualTo("Jump");
    }

    [Test]
    public async Task IsDownShouldBeFalseBeforeAnyInput()
    {
        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeTrueWhileItsKeyIsHeld()
    {
        _input.Press(Scancode.Space);

        bool down = Jump.IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAKeyItIsNotBoundTo()
    {
        _input.Press(Scancode.Enter);

        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAKeyThatKhaosDoesNotKnow()
    {
        _input.Press((Scancode)512);

        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeTrueWhileItsGamepadButtonIsHeld()
    {
        _input.Connect(0);
        _input.Press(0, GamepadButton.South);

        bool down = Jump.IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeTrueWhileItsMouseButtonIsHeld()
    {
        _input.Press(MouseButton.Left);

        bool down = _input.Everyone.Button(TestInput.Fire).IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceItsKeyIsReleased()
    {
        _input.Press(Scancode.Space);
        _input.Release(Scancode.Space);

        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceItsGamepadButtonIsReleased()
    {
        _input.Connect(0);
        _input.Press(0, GamepadButton.South);
        _input.Release(0, GamepadButton.South);

        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceItsMouseButtonIsReleased()
    {
        _input.Press(MouseButton.Left);
        _input.Release(MouseButton.Left);

        bool down = _input.Everyone.Button(TestInput.Fire).IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAnotherMouseButton()
    {
        _input.Press(MouseButton.Right);

        bool down = _input.Everyone.Button(TestInput.Fire).IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldStayTrueWhileAnotherOfItsBindingsIsHeld()
    {
        _input.Connect(0);
        _input.Press(Scancode.Space);
        _input.Press(0, GamepadButton.South);
        _input.Release(Scancode.Space);

        bool down = Jump.IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceTheGamepadLeavesWithItsButtonHeld()
    {
        _input.Connect(0);
        _input.Press(0, GamepadButton.South);
        _input.Disconnect(0);

        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldStayTrueOnceTheFrameEnds()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();

        bool down = Jump.IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseBeforeAnyInput()
    {
        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueOnceItsKeyGoesDown()
    {
        _input.Press(Scancode.Space);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseOnceTheFrameEnds()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseAfterAPause()
    {
        _input.Press(Scancode.Space);
        _input.ForgetPresses();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheFirstStepAfterAPause()
    {
        _input.Press(Scancode.Space);
        _input.ForgetPresses();
        _input.BeginStep();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldStayTrueForATapShorterThanAFrame()
    {
        _input.Press(Scancode.Space);
        _input.Release(Scancode.Space);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseWhenASecondBindingGoesDownWhileTheFirstIsHeld()
    {
        _input.Connect(0);
        _input.Press(Scancode.Space);
        _input.EndFrame();
        _input.Press(0, GamepadButton.South);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheFirstStepAfterThePress()
    {
        _input.Press(Scancode.Space);
        _input.BeginStep();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheSecondStep()
    {
        _input.Press(Scancode.Space);
        _input.BeginStep();
        _input.EndStep();
        _input.BeginStep();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldStayTrueForTheFrameOnceTheStepEnds()
    {
        _input.Press(Scancode.Space);
        _input.BeginStep();
        _input.EndStep();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldWaitForTheNextStepThroughAFrameWithoutOne()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();
        _input.BeginStep();

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseBeforeAnyInput()
    {
        bool released = Jump.WasReleased;

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueOnceItsKeyGoesUp()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();
        _input.Release(Scancode.Space);

        bool released = Jump.WasReleased;

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseWhileAnotherOfItsBindingsIsHeld()
    {
        _input.Connect(0);
        _input.Press(Scancode.Space);
        _input.Press(0, GamepadButton.South);
        _input.EndFrame();
        _input.Release(Scancode.Space);

        bool released = Jump.WasReleased;

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseOnceTheFrameEnds()
    {
        _input.Press(Scancode.Space);
        _input.Release(Scancode.Space);
        _input.EndFrame();

        bool released = Jump.WasReleased;

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueInTheFirstStepAfterTheRelease()
    {
        _input.Press(Scancode.Space);
        _input.Release(Scancode.Space);
        _input.BeginStep();

        bool released = Jump.WasReleased;

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseInTheSecondStep()
    {
        _input.Press(Scancode.Space);
        _input.Release(Scancode.Space);
        _input.BeginStep();
        _input.EndStep();
        _input.BeginStep();

        bool released = Jump.WasReleased;

        await released.Should().BeFalse();
    }

    [Test]
    public async Task BindingsShouldBeTheBindingsOfTheAction()
    {
        InputBinding[] expected = [Scancode.Space, GamepadButton.South];

        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RebindShouldReplaceTheBindings()
    {
        InputBinding[] expected = [Scancode.Up];
        Jump.Rebind(Scancode.Up);

        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task RebindShouldLetTheNewKeyDriveTheAction()
    {
        Jump.Rebind(Scancode.Up);
        _input.Press(Scancode.Up);

        bool down = Jump.IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task RebindShouldStopTheOldKeyFromDrivingTheAction()
    {
        Jump.Rebind(Scancode.Up);
        _input.Press(Scancode.Space);

        bool down = Jump.IsDown;

        await down.Should().BeFalse();
    }

    [Test]
    public async Task RebindShouldReadAKeyHeldSinceBefore()
    {
        _input.Press(Scancode.Up);
        Jump.Rebind(Scancode.Up);

        bool down = Jump.IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task RebindShouldNotCountAKeyHeldSinceBeforeAsAPress()
    {
        _input.Press(Scancode.Up);
        _input.EndFrame();
        Jump.Rebind(Scancode.Up);

        bool pressed = Jump.WasPressed;

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task RebindShouldReleaseAnActionHeldThroughTheBindingItLost()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();
        Jump.Rebind(Scancode.Up);

        bool released = Jump.WasReleased;

        await released.Should().BeTrue();
    }

    [Test]
    public async Task RebindShouldReleaseTheActionInTheNextStepToo()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();
        Jump.Rebind(Scancode.Up);
        _input.BeginStep();

        bool released = Jump.WasReleased;

        await released.Should().BeTrue();
    }

    [Test]
    public async Task RebindShouldReleaseTheActionForOneFrameOnly()
    {
        _input.Press(Scancode.Space);
        _input.EndFrame();
        Jump.Rebind(Scancode.Up);
        _input.EndFrame();

        bool released = Jump.WasReleased;

        await released.Should().BeFalse();
    }

    [Test]
    public async Task RebindShouldNotReleaseAnActionThatWasUp()
    {
        Jump.Rebind(Scancode.Up);

        bool released = Jump.WasReleased;

        await released.Should().BeFalse();
    }

    [Test]
    public async Task RebindShouldLeaveTheActionWithNoBindings()
    {
        Jump.Rebind();

        int count = Jump.Bindings.Length;

        await count.Should().BeZero();
    }

    [Test]
    public async Task RebindShouldRefuseABindingThatIsNotAButton()
    {
        InputButton jump = Jump;

        await Assert.That(() => jump.Rebind(GamepadStick.Left))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task RebindShouldSayThatABindingIsEmpty()
    {
        InputButton jump = Jump;

        await Assert.That(() => jump.Rebind(default(InputBinding)))
                    .ThrowsExactly<ArgumentException>()
                    .WithMessageContaining("An empty binding cannot drive a button action.");
    }

    [Test]
    public async Task RebindShouldChangeTheBindingsOfEveryPlayer()
    {
        InputBinding[] expected = [Scancode.Up];
        Jump.Rebind(Scancode.Up);

        InputBinding[] bindings = _input.Table.Players[2].Actions.Button(TestInput.Jump).Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ResetBindingsShouldGiveBackTheBindingsTheGameStartedWith()
    {
        InputBinding[] expected = [Scancode.Space, GamepadButton.South];
        Jump.Rebind(Scancode.Up);
        Jump.ResetBindings();

        InputBinding[] bindings = Jump.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ResetBindingsShouldLetTheFirstKeyDriveTheActionAgain()
    {
        Jump.Rebind(Scancode.Up);
        Jump.ResetBindings();
        _input.Press(Scancode.Space);

        bool down = Jump.IsDown;

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldThrowForAnEmptyButton()
    {
        InputButton empty = default;

        await Assert.That(() => empty.IsDown)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("This button is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");
    }

    [Test]
    public async Task ToStringShouldGiveTheNameAndUp()
    {
        string text = Jump.ToString();

        await text.Should().BeEqualTo("Jump: up");
    }

    [Test]
    public async Task ToStringShouldGiveTheNameAndDownWhileHeld()
    {
        _input.Press(Scancode.Space);

        string text = Jump.ToString();

        await text.Should().BeEqualTo("Jump: down");
    }

    [Test]
    public async Task ToStringShouldSayAnEmptyButtonIsEmpty()
    {
        string text = default(InputButton).ToString();

        await text.Should().BeEqualTo("InputButton, empty");
    }
}
