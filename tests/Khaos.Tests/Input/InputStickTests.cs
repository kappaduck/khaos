// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;
using System.Numerics;
using TUnit.Assertions.Enums;
using TUnit.Core.Executors;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class InputStickTests
{
    private readonly TestInput _input = new();

    private InputStick Move => _input.Everyone.Stick(TestInput.Move);

    [Test]
    public async Task NameShouldBeTheNameOfTheAction()
    {
        string name = Move.Name;

        await name.Should().BeEqualTo("Move");
    }

    [Test]
    public async Task ValueShouldBeZeroBeforeAnyInput()
    {
        Vector2 value = Move.Value;

        await value.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task ValueShouldPointRightWhileTheRightKeyIsHeld()
    {
        _input.Press(Scancode.D);

        Vector2 value = Move.Value;

        await value.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task ValueShouldPointUpWithANegativeYWhileTheUpKeyIsHeld()
    {
        _input.Press(Scancode.W);

        Vector2 value = Move.Value;

        await value.Should().BeEqualTo(-Vector2.UnitY);
    }

    [Test]
    public async Task ValueShouldHaveALengthOfOneInADiagonal()
    {
        _input.Press(Scancode.W);
        _input.Press(Scancode.D);

        float length = Move.Value.Length();

        await length.Should().BeCloseTo(1f, 0.0001f);
    }

    [Test]
    public async Task ValueShouldPointHalfwayInADiagonal()
    {
        _input.Press(Scancode.W);
        _input.Press(Scancode.D);

        Vector2 value = Move.Value;

        await value.X.Should().BeCloseTo(-value.Y, 0.0001f);
    }

    [Test]
    public async Task ValueShouldFollowTheStickOfAGamepad()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftY, 1f);

        Vector2 value = Move.Value;

        await value.Should().BeEqualTo(Vector2.UnitY);
    }

    [Test]
    public async Task ValueShouldTakeTheKeysWhenTheyPushFurtherThanTheStick()
    {
        _input.Connect(0);
        _input.Push(0, GamepadAxis.LeftY, 0.5f);
        _input.Press(Scancode.D);

        Vector2 value = Move.Value;

        await value.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task ValueShouldTakeTheFirstBindingWhenTwoPushAsFar()
    {
        _input.Connect(0);
        _input.Press(Scancode.A);
        _input.Push(0, GamepadAxis.LeftX, 1f);

        Vector2 value = _input.Everyone.Stick(TestInput.Move).Value;

        await value.Should().BeEqualTo(-Vector2.UnitX);
    }

    [Test]
    public async Task ValueShouldTakeTheGamepadThatPushesFurthest()
    {
        _input.Connect(0);
        _input.Connect(2);
        _input.Push(0, GamepadAxis.LeftX, 0.5f);
        _input.Push(2, GamepadAxis.LeftY, 1f);

        Vector2 value = Move.Value;

        await value.Should().BeEqualTo(Vector2.UnitY);
    }

    [Test]
    public async Task ValueShouldReadFourButtonsOfAGamepad()
    {
        _input.Connect(0);
        _input.Press(0, GamepadButton.DPadDown);
        Move.Rebind(InputBinding.Buttons(GamepadButton.DPadLeft, GamepadButton.DPadRight, GamepadButton.DPadUp, GamepadButton.DPadDown));

        Vector2 value = Move.Value;

        await value.Should().BeEqualTo(Vector2.UnitY);
    }

    [Test]
    public async Task ValueOfPlayerZeroShouldReadTheKeyboard()
    {
        _input.Press(Scancode.D);

        Vector2 value = _input.Table.Players[0].Actions.Stick(TestInput.Move).Value;

        await value.Should().BeEqualTo(Vector2.UnitX);
    }

    [Test]
    public async Task ValueOfAnotherPlayerShouldNotReadTheKeyboard()
    {
        _input.Press(Scancode.D);

        Vector2 value = _input.Table.Players[1].Actions.Stick(TestInput.Move).Value;

        await value.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task ValueOfAPlayerShouldReadTheGamepadOfItsSeat()
    {
        _input.Connect(3);
        _input.Push(3, GamepadAxis.LeftX, -1f);

        Vector2 value = _input.Table.Players[3].Actions.Stick(TestInput.Move).Value;

        await value.Should().BeEqualTo(-Vector2.UnitX);
    }

    [Test]
    public async Task RebindShouldRefuseABindingThatIsNotAStick()
    {
        InputStick move = Move;

        await Assert.That(() => move.Rebind(GamepadAxis.LeftX))
                    .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task ResetBindingsShouldGiveBackTheBindingsTheGameStartedWith()
    {
        InputBinding[] expected = [InputBinding.Keys(Scancode.A, Scancode.D, Scancode.W, Scancode.S), GamepadStick.Left];
        Move.Rebind(GamepadStick.Right);
        Move.ResetBindings();

        InputBinding[] bindings = Move.Bindings.ToArray();

        await bindings.Should().BeEquivalentTo(expected, EqualityComparer<InputBinding>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task ValueShouldThrowForAnEmptyStick()
    {
        InputStick empty = default;

        await Assert.That(() => empty.Value)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("This stick is empty. Read it from Actions, or from the Actions of a player, in Initialize or later.");
    }

    [Test]
    [Culture("en-US")]
    public async Task ToStringShouldGiveTheNameAndTheValue()
    {
        _input.Press(Scancode.D);

        string text = Move.ToString();

        await text.Should().BeEqualTo("Move: <1, 0>");
    }

    [Test]
    public async Task ToStringShouldSayAnEmptyStickIsEmpty()
    {
        string text = default(InputStick).ToString();

        await text.Should().BeEqualTo("InputStick, empty");
    }
}
