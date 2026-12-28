// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Tests;

internal sealed class Game2DTests
{
    private readonly Game2D _game = Game2D.Mock(1280, 720);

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
                    .Throws<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Window is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task AssetsShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Assets)
                    .Throws<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Assets is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task ClockShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Clock)
                    .Throws<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Clock is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task KeyboardShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Keyboard)
                    .Throws<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Keyboard is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task MouseShouldThrowBeforeTheGameStarts()
    {
        await Assert.That(() => _game.Mouse)
                    .Throws<InvalidOperationException>()
                    .WithMessage("The game is still being created, so Mouse is not ready yet. Use it from Initialize or later.");
    }

    [Test]
    public async Task ConstructorShouldRejectAWidthOfZero()
    {
        await Assert.That(static () => Game2D.Mock(0, 720))
                    .Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorShouldRejectANegativeHeight()
    {
        await Assert.That(static () => Game2D.Mock(1280, -720))
                    .Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorWithATitleShouldRejectAWidthOfZero()
    {
        await Assert.That(static () => Game2D.Mock("Title", 0, 720))
                    .Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task ConstructorWithATitleShouldRejectANegativeHeight()
    {
        await Assert.That(static () => Game2D.Mock("Title", 1280, -720))
                    .Throws<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task OnQuitRequestedShouldExitTheGameByDefault()
    {
        _game.OnQuitRequested();

        await _game.ExitRequested.Should().BeTrue();
    }
}
