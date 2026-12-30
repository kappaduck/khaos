// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests;

internal sealed class Game2DTests
{
    private readonly GameContext _context;
    private readonly Game2D _game = Game2D.Mock(1280, 720);
    private readonly InputDevices _input = TestEngine.DevicesWith(new GamepadSeats());

    public Game2DTests()
    {
        _context = new GameContext(new AssetLibrary(), new GameClock(SteppedClock.Frequency), _input, new Window());
    }

    [Test]
    public async Task ExitShouldAskTheGameToStop()
    {
        _game.Exit();

        await _game.ExitRequested.Should().BeTrue();
    }

    [Test]
    public async Task ResetShouldClearTheExit()
    {
        _game.Exit();

        _game.Reset();

        await _game.ExitRequested.Should().BeFalse();
    }

    [Test]
    public async Task ApplyToShouldGiveTheTitleAndTheSizeOfTheGame()
    {
        Game2D game = Game2D.Mock("Title", 1280, 720);
        WindowOptions options = new();

        game.ApplyTo(options);

        await options.Title.Should().BeEqualTo("Title");
        await options.Width.Should().BeEqualTo(1280);
        await options.Height.Should().BeEqualTo(720);
    }

    [Test]
    public async Task ApplyToShouldKeepTheTitleWhenTheGameGivesNone()
    {
        WindowOptions options = new() { Title = "Rubber Duck!" };

        _game.ApplyTo(options);

        await options.Title.Should().BeEqualTo("Rubber Duck!");
    }

    [Test]
    public async Task BoundsShouldCoverTheWholeGameBeforeItStarts()
    {
        await _game.Bounds.Should().BeEqualTo(new Rect(0f, 0f, 1280f, 720f));
    }

    [Test]
    public async Task WindowShouldThrowBeforeTheWindowOpens()
    {
        await Assert.That(() => _game.Window)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Window is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task AssetsShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Assets)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Assets is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task ClockShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Clock)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Clock is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task KeyboardShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Keyboard)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Keyboard is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task MouseShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Mouse)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Mouse is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task GamepadsShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Gamepads)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Gamepads is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task ActionsShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Actions)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Actions is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task PlayersShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Players.Length)
                    .ThrowsExactly<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Players is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task AttachShouldGiveTheActions()
    {
        _game.Attach(_context);

        await _game.Actions.Should().BeSameReferenceAs(_input.Actions);
    }

    [Test]
    public async Task AttachShouldGiveTheAssets()
    {
        _game.Attach(_context);

        await _game.Assets.Should().BeSameReferenceAs(_context.Assets);
    }

    [Test]
    public async Task AttachShouldGiveTheClock()
    {
        _game.Attach(_context);

        await _game.Clock.Should().BeSameReferenceAs(_context.Clock);
    }

    [Test]
    public async Task AttachShouldGiveTheGamepads()
    {
        _game.Attach(_context);

        await _game.Gamepads.Should().BeSameReferenceAs(_input.Gamepads);
    }

    [Test]
    public async Task AttachShouldGiveTheKeyboard()
    {
        _game.Attach(_context);

        await _game.Keyboard.Should().BeSameReferenceAs(_input.Keyboard);
    }

    [Test]
    public async Task AttachShouldGiveTheMouse()
    {
        _game.Attach(_context);

        await _game.Mouse.Should().BeSameReferenceAs(_input.Mouse);
    }

    [Test]
    public async Task AttachShouldGiveThePlayers()
    {
        _game.Attach(_context);

        PlayerInput player = _game.Players[1];

        await player.Should().BeSameReferenceAs(_input.Players[1]);
    }

    [Test]
    public async Task AttachShouldGiveTheWindow()
    {
        _game.Attach(_context);

        await _game.Window.Should().BeSameReferenceAs(_context.Window);
    }

    [Test]
    public async Task ConstructorShouldRejectAWidthOfZero()
    {
        await Assert.That(static () => Game2D.Mock(0, 720))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorShouldRejectANegativeHeight()
    {
        await Assert.That(static () => Game2D.Mock(1280, -720))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorWithATitleShouldRejectAWidthOfZero()
    {
        await Assert.That(static () => Game2D.Mock("Title", 0, 720))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorWithATitleShouldRejectANegativeHeight()
    {
        await Assert.That(static () => Game2D.Mock("Title", 1280, -720))
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task OnQuitRequestedShouldExitTheGameByDefault()
    {
        _game.OnQuitRequested();

        await _game.ExitRequested.Should().BeTrue();
    }
}
