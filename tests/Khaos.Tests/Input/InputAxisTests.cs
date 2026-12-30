// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputAxisTests
{
    private readonly TestInput _input = new();

    private InputAxis Turn => _input.Everyone.Axis(TestInput.Turn);

    [Test]
    public async Task NameShouldBeTheNameOfTheAction()
    {
        string name = Turn.Name;

        await name.Should().BeEqualTo("Turn");
    }

    [Test]
    public async Task ValueShouldBeZeroBeforeAnyInput()
    {
        float value = Turn.Value;

        await value.Should().BeZero();
    }

    [Test]
    public async Task ValueShouldBeOneWhileItsPositiveKeyIsHeld()
    {
        _input.Press(Scancode.D);

        float value = Turn.Value;

        await value.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ValueShouldBeMinusOneWhileItsNegativeKeyIsHeld()
    {
        _input.Press(Scancode.A);

        float value = Turn.Value;

        await value.Should().BeEqualTo(-1f);
    }

    [Test]
    public async Task ValueShouldBeZeroWhileBothKeysAreHeld()
    {
        _input.Press(Scancode.A);
        _input.Press(Scancode.D);

        float value = Turn.Value;

        await value.Should().BeZero();
    }

    [Test]
    public async Task ValueShouldFollowTheStickOfAGamepad()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        float value = Turn.Value;

        await value.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ValueShouldRemoveTheDeadZoneOfTheStick()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 0.1f);

        float value = Turn.Value;

        await value.Should().BeZero();
    }

    [Test]
    public async Task ValueShouldTakeTheStrongestOfTheKeysAndTheStick()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftX, 0.5f);
        _input.Press(Scancode.A);

        float value = Turn.Value;

        await value.Should().BeEqualTo(-1f);
    }

    [Test]
    public async Task ValueShouldTakeTheFirstBindingWhenTwoPushAsFar()
    {
        _input.Connect(0);
        _input.Press(Scancode.A);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        float value = _input.Everyone.Axis(TestInput.Turn).Value;

        await value.Should().BeEqualTo(-1f);
    }

    [Test]
    public async Task ValueShouldTakeTheStrongestOfTwoGamepads()
    {
        _input.Connect(0);
        _input.Connect(1);
        _input.Push(0, GamepadAxis.LeftX, 0.5f);
        _input.Push(1, GamepadAxis.LeftX, -1f);

        float value = Turn.Value;

        await value.Should().BeEqualTo(-1f);
    }

    [Test]
    [Arguments(GamepadAxis.LeftY)]
    [Arguments(GamepadAxis.RightX)]
    [Arguments(GamepadAxis.RightY)]
    public async Task ValueShouldFollowTheAxisOfTheStickItIsBoundTo(GamepadAxis axis)
    {
        _input.Connect(0);
        _input.Push(0, axis, -1f);
        Turn.Rebind(axis);

        float value = Turn.Value;

        await value.Should().BeEqualTo(-1f);
    }

    [Test]
    [Arguments(GamepadAxis.LeftTrigger)]
    [Arguments(GamepadAxis.RightTrigger)]
    public async Task ValueShouldReadATriggerFromZeroToOne(GamepadAxis trigger)
    {
        _input.Connect(0);
        _input.Push(0, trigger, 0.25f);
        Turn.Rebind(trigger);

        float value = Turn.Value;

        await value.Should().BeEqualTo(0.25f);
    }

    [Test]
    public async Task ValueShouldReadOneKeyFromZeroToOne()
    {
        _input.Press(Scancode.LeftShift);
        Turn.Rebind(Scancode.LeftShift);

        float value = Turn.Value;

        await value.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ValueShouldBeZeroWhileItsOneKeyIsUp()
    {
        Turn.Rebind(Scancode.LeftShift);

        float value = Turn.Value;

        await value.Should().BeZero();
    }

    [Test]
    public async Task ValueShouldReadOneButtonOfAGamepadFromZeroToOne()
    {
        _input.Connect(0);
        _input.Press(0, GamepadButton.RightShoulder);
        Turn.Rebind(GamepadButton.RightShoulder);

        float value = Turn.Value;

        await value.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ValueShouldBeZeroWhileItsOneButtonIsUp()
    {
        _input.Connect(0);
        Turn.Rebind(GamepadButton.South);

        float value = Turn.Value;

        await value.Should().BeZero();
    }

    [Test]
    public async Task ValueShouldReadTwoButtonsOfAGamepad()
    {
        _input.Connect(0);
        _input.Press(0, GamepadButton.DPadLeft);
        Turn.Rebind(InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight));

        float value = Turn.Value;

        await value.Should().BeEqualTo(-1f);
    }

    [Test]
    public async Task ValueOfAPlayerShouldReadTheGamepadOfItsSeatOnly()
    {
        _input.Connect(0);
        _input.Connect(1);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        float value = _input.Table.Players[1].Actions.Axis(TestInput.Turn).Value;

        await value.Should().BeZero();
    }

    [Test]
    public async Task ValueOfPlayerZeroShouldReadTheKeyboard()
    {
        _input.Press(Scancode.D);

        float value = _input.Table.Players[0].Actions.Axis(TestInput.Turn).Value;

        await value.Should().BeEqualTo(1f);
    }

    [Test]
    public async Task ValueOfAnotherPlayerShouldNotReadTheKeyboard()
    {
        _input.Press(Scancode.D);

        float value = _input.Table.Players[1].Actions.Axis(TestInput.Turn).Value;

        await value.Should().BeZero();
    }

    [Test]
    public async Task RebindShouldRefuseABindingThatIsNotAnAxis()
    {
        InputAxis turn = Turn;

        await Assert.That(() => turn.Rebind(MouseButton.Left))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task BindingsShouldBeTheBindingsOfTheAction()
    {
        InputBinding[] expected = [InputBinding.Keys(Scancode.A, Scancode.D), GamepadAxis.LeftX];

        InputBinding[] bindings = Turn.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ResetBindingsShouldGiveBackTheBindingsTheGameStartedWith()
    {
        InputBinding[] expected = [InputBinding.Keys(Scancode.A, Scancode.D), GamepadAxis.LeftX];
        Turn.Rebind(GamepadAxis.RightX);
        Turn.ResetBindings();

        InputBinding[] bindings = Turn.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ValueShouldThrowForAnEmptyAxis()
    {
        InputAxis empty = default;

        await Assert.That(() => empty.Value)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("This axis is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");
    }

    [Test]
    public async Task ToStringShouldGiveTheNameAndTheValue()
    {
        _input.Press(Scancode.A);

        string text = Turn.ToString();

        await text.Should().BeEqualTo("Turn: -1");
    }

    [Test]
    public async Task ToStringShouldSayAnEmptyAxisIsEmpty()
    {
        string text = default(InputAxis).ToString();

        await text.Should().BeEqualTo("InputAxis, empty");
    }
}
