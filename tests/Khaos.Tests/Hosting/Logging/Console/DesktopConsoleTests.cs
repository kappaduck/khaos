// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Hosting.Logging.Console;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Hosting.Logging.Console;

internal sealed class DesktopConsoleTests : IDisposable
{
    private readonly StringWriter _error = new();
    private readonly ConsoleLogOptions _options = new() { TimestampFormat = "" };
    private readonly StringWriter _output = new();

    public void Dispose()
    {
        _error.Dispose();
        _output.Dispose();
    }

    [Test]
    public async Task WriteShouldSendInformationToTheOutput()
    {
        ConsoleEntry entry = new(null, LogLevel.Information, "Level Forest loaded.", null);

        using (DesktopConsole console = new(_options, _output, _error, false, false, null))
            console.Write(in entry);

        await _output.ToString().Should().BeEqualTo($"[info]:  Level Forest loaded.{Environment.NewLine}");
    }

    [Test]
    public async Task WriteShouldSendAWarningToTheErrorOutput()
    {
        ConsoleEntry entry = new(null, LogLevel.Warning, "The ball fell off the table.", null);

        using (DesktopConsole console = new(_options, _output, _error, false, false, null))
            console.Write(in entry);

        await _error.ToString().Should().BeEqualTo($"[warn]:  The ball fell off the table.{Environment.NewLine}");
    }

    [Test]
    public async Task WriteShouldColorTheTagWhenTheOutputHasColors()
    {
        ConsoleEntry entry = new(null, LogLevel.Information, "Level Forest loaded.", null);

        using (DesktopConsole console = new(_options, _output, _error, true, true, null))
            console.Write(in entry);

        await _output.ToString().Should().BeEqualTo($"\e[32m[info]\e[39m:  Level Forest loaded.{Environment.NewLine}");
    }

    [Test]
    [Arguments(null, true)]
    [Arguments("", true)]
    [Arguments("1", false)]
    public async Task UsesColorsShouldFollowNoColorByDefault(string? noColor, bool expected)
    {
        bool colored = DesktopConsole.UsesColors(ConsoleColorMode.Auto, false, true, noColor);

        await colored.Should().BeEqualTo(expected);
    }

    [Test]
    public async Task UsesColorsShouldPreferTheSettingToNoColor()
    {
        bool colored = DesktopConsole.UsesColors(ConsoleColorMode.Always, false, true, "1");

        await colored.Should().BeTrue();
    }

    [Test]
    public async Task UsesColorsShouldReturnFalseWhenTheSettingIsNever()
    {
        bool colored = DesktopConsole.UsesColors(ConsoleColorMode.Never, false, true, null);

        await colored.Should().BeFalse();
    }
}
