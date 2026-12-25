// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

internal sealed class EngineArgumentsTests
{
    private readonly EngineArguments _arguments = new() { Game = Game2D.Mock(30, 30).Object };

    [Test]
    public async Task ClockShouldBeTheSystemClockByDefault()
    {
        await _arguments.Clock.Should().BeSameReferenceAs(TimeProvider.System);
    }

    [Test]
    public async Task LoggersShouldLogNothingByDefault()
    {
        await _arguments.Loggers.Should().BeSameReferenceAs(NullLoggerFactory.Instance);
    }

    [Test]
    public async Task ServicesShouldBeNullByDefault()
    {
        await _arguments.Services.Should().BeNull();
    }

    [Test]
    public async Task WindowShouldNotBeOpenByDefault()
    {
        await Assert.That(() => _arguments.Window.Title)
                    .Throws<InvalidOperationException>();
    }

    [Test]
    public async Task GraphicsShouldWaitForTheScreenByDefault()
    {
        await _arguments.Graphics.VSync.Should().BeEqualTo(VSync.Enabled);
    }
}
