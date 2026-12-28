// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Input;
using System.Diagnostics;
using System.Reflection;
using TUnit.Assertions.Enums;

namespace KappaDuck.Khaos.Tests.Input;

internal sealed class KeyboardTests
{
    private const Scancode OutOfRange = (Scancode)512;

    private readonly Keyboard _keyboard = new();

    [Test]
    public async Task IsDownShouldBeFalseBeforeAnyKey()
    {
        bool down = _keyboard.IsDown(Scancode.Space);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeTrueWhileTheKeyIsHeld()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));

        bool down = _keyboard.IsDown(Scancode.Space);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAnotherKey()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));

        bool down = _keyboard.IsDown(Scancode.Enter);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldBeFalseOnceTheKeyIsReleased()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));

        bool down = _keyboard.IsDown(Scancode.Space);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task IsDownShouldStayTrueOnceTheFrameEnds()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.EndFrame();

        bool down = _keyboard.IsDown(Scancode.Space);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeTrueForTheLastKey()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.RightMeta)));

        bool down = _keyboard.IsDown(Scancode.RightMeta);

        await down.Should().BeTrue();
    }

    [Test]
    public async Task IsDownShouldBeFalseForAKeyOutOfRange()
    {
        _keyboard.Apply(new Event(new KeyPressed(OutOfRange)));

        bool down = _keyboard.IsDown(OutOfRange);

        await down.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseBeforeAnyKey()
    {
        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheFrameOfThePress()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseOnceTheFrameEnds()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.EndFrame();

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeTrueForATapShorterThanAFrame()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeTrueInTheFirstStepAfterThePress()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.BeginStep();

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheSecondStep()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.BeginStep();
        _keyboard.EndStep();
        _keyboard.BeginStep();

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldWaitForTheNextStepThroughAFrameWithoutOne()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.EndFrame();
        _keyboard.BeginStep();

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldStayTrueAfterTheStepsOfItsFrame()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.BeginStep();
        _keyboard.EndStep();

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeTrue();
    }

    [Test]
    public async Task WasPressedShouldBeFalseAfterAPause()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.ForgetPresses();

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseInTheFirstStepAfterAPause()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.ForgetPresses();
        _keyboard.BeginStep();

        bool pressed = _keyboard.WasPressed(Scancode.Space);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasPressedShouldBeFalseForAKeyOutOfRange()
    {
        _keyboard.Apply(new Event(new KeyPressed(OutOfRange)));

        bool pressed = _keyboard.WasPressed(OutOfRange);

        await pressed.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseWhileTheKeyIsHeld()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueInTheFrameOfTheRelease()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.EndFrame();
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseOnceTheFrameEnds()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));
        _keyboard.EndFrame();

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueForATapShorterThanAFrame()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeTrueInTheFirstStepAfterTheRelease()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));
        _keyboard.BeginStep();

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldBeFalseInTheSecondStep()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));
        _keyboard.BeginStep();
        _keyboard.EndStep();
        _keyboard.BeginStep();

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeFalse();
    }

    [Test]
    public async Task WasReleasedShouldWaitForTheNextStepThroughAFrameWithoutOne()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));
        _keyboard.EndFrame();
        _keyboard.BeginStep();

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task WasReleasedShouldStayTrueAfterAPause()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyReleased(Scancode.Space)));
        _keyboard.ForgetPresses();

        bool released = _keyboard.WasReleased(Scancode.Space);

        await released.Should().BeTrue();
    }

    [Test]
    public async Task ApplyShouldIgnoreAnEventThatIsNotAKey()
    {
        Event resized = new(new WindowFocusLost());

        _keyboard.Apply(in resized);

        await _keyboard.IsDown(Scancode.Unknown).Should().BeFalse();
    }

    [Test]
    public async Task DebugViewShouldListTheKeysDown()
    {
        _keyboard.Apply(new Event(new KeyPressed(Scancode.Space)));
        _keyboard.Apply(new Event(new KeyPressed(Scancode.A)));

        Scancode[] down = new Keyboard.DebugView(_keyboard).Down;

        await down.Should().BeEquivalentTo([Scancode.A, Scancode.Space], EqualityComparer<Scancode>.Default, CollectionOrdering.Matching);
    }

    [Test]
    public async Task DebuggerTypeProxyShouldBeTheDebugView()
    {
        DebuggerTypeProxyAttribute? proxy = typeof(Keyboard).GetCustomAttribute<DebuggerTypeProxyAttribute>();
        string? name = proxy?.ProxyTypeName;

        await name.Should().BeEqualTo(typeof(Keyboard.DebugView).AssemblyQualifiedName);
    }
}
