// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class MouseTests
{
    private static readonly Point _corner = new(40f, 30f);
    private static readonly Vector2 _oneNotch = new(0f, 1f);
    private static readonly Vector2 _toRight = new(5f, 0f);

    private readonly Mouse _mouse = new();

    [Test]
    public async Task PositionShouldBeTheOriginBeforeTheMouseMoves()
    {
        Point position = _mouse.Position;

        await position.Should().BeEqualTo(Point.Zero);
    }

    [Test]
    public async Task PositionShouldFollowAMove()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));

        Point position = _mouse.Position;

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task PositionShouldFollowAPress()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));

        Point position = _mouse.Position;

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task PositionShouldFollowARelease()
    {
        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        Point position = _mouse.Position;

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task PositionShouldFollowAScroll()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        Point position = _mouse.Position;

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task PositionShouldStayOnceTheFrameEnds()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));
        _mouse.EndFrame();

        Point position = _mouse.Position;

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task InWindowShouldBeFalseBeforeTheMouseEnters()
    {
        bool inWindow = _mouse.InWindow;

        await inWindow.Should().BeFalse();
    }

    [Test]
    public async Task InWindowShouldBeTrueOnceTheMouseEnters()
    {
        _mouse.Apply(new Event(new MouseEntered()));

        bool inWindow = _mouse.InWindow;

        await inWindow.Should().BeTrue();
    }

    [Test]
    public async Task InWindowShouldBeFalseOnceTheMouseExits()
    {
        _mouse.Apply(new Event(new MouseEntered()));
        _mouse.Apply(new Event(new MouseExited()));

        bool inWindow = _mouse.InWindow;

        await inWindow.Should().BeFalse();
    }

    [Test]
    public async Task InWindowShouldStayOnceTheFrameEnds()
    {
        _mouse.Apply(new Event(new MouseEntered()));
        _mouse.EndFrame();

        bool inWindow = _mouse.InWindow;

        await inWindow.Should().BeTrue();
    }

    [Test]
    public async Task DeltaShouldBeZeroBeforeTheMouseMoves()
    {
        Vector2 delta = _mouse.Delta;

        await delta.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task DeltaShouldAddTheMovesOfTheFrame()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));

        Vector2 delta = _mouse.Delta;

        await delta.Should().BeEqualTo(new Vector2(10f, 0f));
    }

    [Test]
    public async Task DeltaShouldBeZeroOnceTheFrameEnds()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));
        _mouse.EndFrame();

        Vector2 delta = _mouse.Delta;

        await delta.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task DeltaShouldBeZeroAfterAPause()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));

        _mouse.ForgetPresses();
        Vector2 delta = _mouse.Delta;

        await delta.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task DeltaShouldBeZeroInTheFirstStepAfterAPause()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));

        _mouse.ForgetPresses();
        _mouse.BeginStep();

        Vector2 delta = _mouse.Delta;

        await delta.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task DeltaShouldKeepTheMovesForTheNextStep()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));
        _mouse.EndFrame();

        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));
        _mouse.BeginStep();

        Vector2 delta = _mouse.Delta;

        await delta.Should().BeEqualTo(new Vector2(10f, 0f));
    }

    [Test]
    public async Task DeltaShouldBeZeroInTheSecondStep()
    {
        _mouse.Apply(new Event(new MouseMoved(_corner, _toRight)));

        _mouse.BeginStep();
        _mouse.EndStep();

        _mouse.BeginStep();

        Vector2 delta = _mouse.Delta;

        await delta.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task WheelShouldBeZeroBeforeAScroll()
    {
        Vector2 wheel = _mouse.Wheel;

        await wheel.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task WheelShouldAddTheScrollsOfTheFrame()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        Vector2 wheel = _mouse.Wheel;

        await wheel.Should().BeEqualTo(new Vector2(0f, 2f));
    }

    [Test]
    public async Task WheelShouldBeZeroOnceTheFrameEnds()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));
        _mouse.EndFrame();

        Vector2 wheel = _mouse.Wheel;

        await wheel.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task WheelShouldKeepTheScrollsForTheNextStep()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        _mouse.EndFrame();
        _mouse.BeginStep();

        Vector2 wheel = _mouse.Wheel;

        await wheel.Should().BeEqualTo(_oneNotch);
    }

    [Test]
    public async Task WheelShouldBeZeroInTheSecondStep()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        _mouse.BeginStep();
        _mouse.EndStep();

        _mouse.BeginStep();

        Vector2 wheel = _mouse.Wheel;

        await wheel.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task WheelShouldBeZeroAfterAPause()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));
        _mouse.ForgetPresses();

        Vector2 wheel = _mouse.Wheel;

        await wheel.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task WheelShouldBeZeroInTheFirstStepAfterAPause()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));
        _mouse.ForgetPresses();
        _mouse.BeginStep();

        Vector2 wheel = _mouse.Wheel;

        await wheel.Should().BeEqualTo(Vector2.Zero);
    }

    [Test]
    public async Task WheelNotchesShouldCountTheNotchesOfTheFrame()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        int notches = _mouse.WheelNotches;

        await notches.Should().BeEqualTo(2);
    }

    [Test]
    public async Task WheelNotchesShouldBeNegativeTowardsThePlayer()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(-_oneNotch, _corner)));

        int notches = _mouse.WheelNotches;

        await notches.Should().BeEqualTo(-1);
    }

    [Test]
    public async Task WheelNotchesShouldWaitForAWholeNotch()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(new Vector2(0f, 0.75f), _corner)));

        int notches = _mouse.WheelNotches;

        await notches.Should().BeZero();
    }

    [Test]
    public async Task WheelNotchesShouldAddThePartsOfANotchAcrossFrames()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(new Vector2(0f, 0.75f), _corner)));
        _mouse.EndFrame();

        _mouse.Apply(new Event(new MouseWheelScrolled(new Vector2(0f, 0.75f), _corner)));

        int notches = _mouse.WheelNotches;

        await notches.Should().BeEqualTo(1);
    }

    [Test]
    public async Task WheelNotchesShouldBeZeroOnceTheFrameEnds()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));
        _mouse.EndFrame();

        int notches = _mouse.WheelNotches;

        await notches.Should().BeZero();
    }

    [Test]
    public async Task WheelNotchesShouldKeepTheNotchesForTheNextStep()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        _mouse.EndFrame();
        _mouse.BeginStep();

        int notches = _mouse.WheelNotches;

        await notches.Should().BeEqualTo(1);
    }

    [Test]
    public async Task WheelNotchesShouldBeZeroInTheSecondStep()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        _mouse.BeginStep();
        _mouse.EndStep();

        _mouse.BeginStep();

        int notches = _mouse.WheelNotches;

        await notches.Should().BeZero();
    }

    [Test]
    public async Task WheelNotchesShouldBeZeroAfterAPause()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));
        _mouse.ForgetPresses();

        int notches = _mouse.WheelNotches;

        await notches.Should().BeZero();
    }

    [Test]
    public async Task WheelNotchesShouldBeZeroInTheFirstStepAfterAPause()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(_oneNotch, _corner)));

        _mouse.ForgetPresses();
        _mouse.BeginStep();

        int notches = _mouse.WheelNotches;

        await notches.Should().BeZero();
    }

    [Test]
    public async Task WheelNotchesShouldForgetThePartOfANotchAfterAPause()
    {
        _mouse.Apply(new Event(new MouseWheelScrolled(new Vector2(0f, 0.75f), _corner)));

        _mouse.ForgetPresses();
        _mouse.Apply(new Event(new MouseWheelScrolled(new Vector2(0f, 0.75f), _corner)));

        int notches = _mouse.WheelNotches;

        await notches.Should().BeZero();
    }

    [Test]
    public async Task IsDownShouldBeFalseBeforeAnyButton()
    {
        bool down = _mouse.IsDown(MouseButton.Left);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeTrueWhileTheButtonIsHeld()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));

        bool down = _mouse.IsDown(MouseButton.Left);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAnotherButton()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));

        bool down = _mouse.IsDown(MouseButton.Right);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceTheButtonIsReleased()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        bool down = _mouse.IsDown(MouseButton.Left);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAButtonThatDoesNotExist()
    {
        const MouseButton none = 0;
        _mouse.Apply(new Event(new MouseButtonPressed(none, _corner, 1)));

        bool down = _mouse.IsDown(none);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheFrameOfThePress()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseOnceTheFrameEnds()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.EndFrame();

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueForAClickShorterThanAFrame()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheFirstStepAfterThePress()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.BeginStep();

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheSecondStep()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));

        _mouse.BeginStep();
        _mouse.EndStep();

        _mouse.BeginStep();

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldReadTheFrameAgainOnceTheStepEnds()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.BeginStep();
        _mouse.EndStep();

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldWaitForTheNextStepThroughAFrameWithoutOne()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));

        _mouse.EndFrame();
        _mouse.BeginStep();

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseAfterAPause()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.ForgetPresses();

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheFirstStepAfterAPause()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.ForgetPresses();
        _mouse.BeginStep();

        bool pressed = _mouse.WasPressed(MouseButton.Left);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldGiveWhereTheButtonWentDown()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseMoved(new Point(90f, 30f), new Vector2(50f, 0f))));

        _ = _mouse.WasPressed(MouseButton.Left, out Point position);

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task WasPressedShouldGiveWhereTheButtonWentDownToTheNextStep()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.EndFrame();

        _mouse.Apply(new Event(new MouseMoved(new Point(90f, 30f), new Vector2(50f, 0f))));
        _mouse.BeginStep();

        _ = _mouse.WasPressed(MouseButton.Left, out Point position);

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task WasPressedShouldGiveAPlaceToEachButton()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Right, new Point(90f, 30f), 1)));

        _ = _mouse.WasPressed(MouseButton.Left, out Point position);

        await position.Should().BeEqualTo(_corner);
    }

    [Test]
    public async Task WasPressedShouldReturnFalseWithAPlaceWhenTheButtonIsUp()
    {
        bool pressed = _mouse.WasPressed(MouseButton.Left, out _);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldReturnFalseWithAPlaceForAButtonThatDoesNotExist()
    {
        const MouseButton none = 0;
        _mouse.Apply(new Event(new MouseButtonPressed(none, _corner, 1)));

        bool pressed = _mouse.WasPressed(none, out _);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseWhileTheButtonIsHeld()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));

        bool released = _mouse.WasReleased(MouseButton.Left);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueInTheFrameOfTheRelease()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.EndFrame();

        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        bool released = _mouse.WasReleased(MouseButton.Left);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseOnceTheFrameEnds()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        _mouse.EndFrame();

        bool released = _mouse.WasReleased(MouseButton.Left);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueInTheFirstStepAfterTheRelease()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        _mouse.EndFrame();
        _mouse.BeginStep();

        bool released = _mouse.WasReleased(MouseButton.Left);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseInTheSecondStep()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        _mouse.BeginStep();
        _mouse.EndStep();

        _mouse.BeginStep();

        bool released = _mouse.WasReleased(MouseButton.Left);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldStayTrueAfterAPause()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Left, _corner, 1)));
        _mouse.Apply(new Event(new MouseButtonReleased(MouseButton.Left, _corner)));

        _mouse.ForgetPresses();

        bool released = _mouse.WasReleased(MouseButton.Left);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task TryGetHeldButtonShouldReturnFalseWhenNoButtonIsHeld()
    {
        bool held = _mouse.TryGetHeldButton(out _);

        await held.Should().BeFalse();
    }

    [Test]
    public async Task TryGetHeldButtonShouldReturnTrueWhileAButtonIsHeld()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Right, _corner, 1)));

        bool held = _mouse.TryGetHeldButton(out _);

        await held.Should().BeTrue();
    }

    [Test]
    public async Task TryGetHeldButtonShouldGiveTheButtonThatIsHeld()
    {
        _mouse.Apply(new Event(new MouseButtonPressed(MouseButton.Right, _corner, 1)));

        _ = _mouse.TryGetHeldButton(out MouseButton button);

        await button.Should().BeEqualTo(MouseButton.Right);
    }

    [Test]
    public async Task CursorVisibleShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _mouse.CursorVisible)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The mouse is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task LockedShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _mouse.Locked)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The mouse is not ready yet. Use it from Initialize or later.");
    }
}
