// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

[NotInParallel(Sequential.Engine)]
internal sealed class MouseCursorTests
{
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly Mouse _mouse = new();

    [Test]
    public async Task CursorVisibleShouldBeTrueByDefault()
    {
        using KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);

        bool visible = _mouse.CursorVisible;

        await visible.Should().BeTrue();
    }

    [Test]
    public async Task CursorVisibleShouldHideTheCursor()
    {
        using KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);

        _mouse.CursorVisible = false;

        await _mouse.CursorVisible.Should().BeFalse();
    }

    [Test]
    public async Task CursorVisibleShouldShowTheCursorAgain()
    {
        using KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);
        _mouse.CursorVisible = false;

        _mouse.CursorVisible = true;

        await _mouse.CursorVisible.Should().BeTrue();
    }

    [Test]
    public async Task LockedShouldBeFalseByDefault()
    {
        using KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);

        bool locked = _mouse.Locked;

        await locked.Should().BeFalse();
    }

    [Test]
    [RealScreenOnly]
    public async Task LockedShouldLockTheMouse()
    {
        using KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);

        _mouse.Locked = true;

        await _mouse.Locked.Should().BeTrue();
    }

    [Test]
    public async Task LockedShouldThrowOnceTheGameHasExited()
    {
        KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);

        engine.Dispose();

        await Assert.That(() => _mouse.Locked).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task CursorVisibleShouldThrowOnceTheGameHasExited()
    {
        KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);

        engine.Dispose();

        await Assert.That(() => _mouse.CursorVisible).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task CursorVisibleShouldThrowFromAnotherThread()
    {
        using KhaosEngine engine = TestEngine.Start(_game, new Keyboard(), _mouse);

        await Assert.That(() => OtherThread.Call(() => _mouse.CursorVisible = false))
                    .Throws<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }
}
