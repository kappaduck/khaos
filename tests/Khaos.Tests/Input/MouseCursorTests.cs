// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Input;

namespace KappaDuck.Khaos.Tests.Input;

[NotInParallel(Sequential.Engine)]
internal sealed class MouseCursorTests : IDisposable
{
    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly RunningLoop _loop;
    private readonly Mouse _mouse = new();

    public MouseCursorTests()
    {
        _loop = TestEngine.Start(_game, new Keyboard(), _mouse);
    }

    public void Dispose() => _loop.Dispose();

    [Test]
    public async Task CursorVisibleShouldBeTrueByDefault()
    {
        bool visible = _mouse.CursorVisible;

        await visible.Should().BeTrue();
    }

    [Test]
    public async Task CursorVisibleShouldHideTheCursor()
    {
        _mouse.CursorVisible = false;

        await _mouse.CursorVisible.Should().BeFalse();
    }

    [Test]
    public async Task CursorVisibleShouldShowTheCursorAgain()
    {
        _mouse.CursorVisible = false;

        _mouse.CursorVisible = true;

        await _mouse.CursorVisible.Should().BeTrue();
    }

    [Test]
    public async Task LockedShouldBeFalseByDefault()
    {
        bool locked = _mouse.Locked;

        await locked.Should().BeFalse();
    }

    [Test]
    [RealScreenOnly]
    public async Task LockedShouldLockTheMouse()
    {
        _mouse.Locked = true;

        await _mouse.Locked.Should().BeTrue();
    }

    [Test]
    public async Task LockedShouldThrowOnceTheGameHasExited()
    {
        _loop.Dispose();

        await Assert.That(() => _mouse.Locked)
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task CursorVisibleShouldThrowOnceTheGameHasExited()
    {
        _loop.Dispose();

        await Assert.That(() => _mouse.CursorVisible)
                    .ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task CursorVisibleShouldThrowFromAnotherThread()
    {
        await Assert.That(() => OtherThread.Call(() => _mouse.CursorVisible = false))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }

    [Test]
    public async Task CursorVisibleShouldThrowWhenAnotherThreadReadsIt()
    {
        await Assert.That(() => OtherThread.Call(() => _ = _mouse.CursorVisible))
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessageContaining("one thread");
    }
}
