// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using System.Runtime.InteropServices;
using TUnit.Core.Enums;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class ShutdownSignalsTests : IDisposable
{
    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly ShutdownSignals _signals = new();

    public void Dispose()
    {
        _signals.Dispose();
        _session.Dispose();
    }

    [Test]
    public async Task HandleShouldCancelTheFirstSignal()
    {
        PosixSignalContext interrupt = new(PosixSignal.SIGINT);

        _signals.Handle(interrupt);

        await interrupt.Cancel.Should().BeTrue();
    }

    [Test]
    public async Task HandleShouldPushAQuitEventForTheFirstSignal()
    {
        _signals.Handle(new PosixSignalContext(PosixSignal.SIGINT));

        await SDLEvents.CountQuit().Should().BeEqualTo(1);
    }

    [Test]
    public async Task HandleShouldLetTheSecondSignalEndTheProcess()
    {
        _signals.Handle(new PosixSignalContext(PosixSignal.SIGINT));
        PosixSignalContext second = new(PosixSignal.SIGINT);

        _signals.Handle(second);

        await second.Cancel.Should().BeFalse();
    }

    [Test]
    public async Task HandleShouldPushOneQuitEventForTwoSignals()
    {
        _signals.Handle(new PosixSignalContext(PosixSignal.SIGINT));
        _signals.Handle(new PosixSignalContext(PosixSignal.SIGINT));

        await SDLEvents.CountQuit().Should().BeEqualTo(1);
    }

    [Test]
    public async Task HandledShouldIncludeTheQuitSignal()
    {
        await ShutdownSignals.Handled.Contains(PosixSignal.SIGQUIT).Should().BeTrue();
    }

    [Test]
    public async Task HandledShouldIncludeTheClosedTerminal()
    {
        await ShutdownSignals.Handled.Contains(PosixSignal.SIGHUP).Should().BeTrue();
    }

    [Test]
    [RunOn(OS.Windows)]
    [Arguments(PosixSignal.SIGTERM)]
    [Arguments(PosixSignal.SIGHUP)]
    public async Task HandleShouldWaitForTheEndOfTheGameWhenWindowsEndsTheProcess(PosixSignal signal)
    {
        bool ended = false;
        Task game = Task.Run(() =>
        {
            ended = true;
            _signals.Dispose();
        });

        _signals.Handle(new PosixSignalContext(signal));
        bool waited = ended;
        await game;

        await waited.Should().BeTrue();
    }

    [Test]
    [RunOn(OS.Windows)]
    [Arguments(PosixSignal.SIGTERM)]
    [Arguments(PosixSignal.SIGHUP)]
    public async Task HandleShouldReturnOnceTheGameHasEndedWhenWindowsEndsTheProcess(PosixSignal signal)
    {
        Task handling = Task.Run(() => _signals.Handle(new PosixSignalContext(signal)));

        _signals.Dispose();

        await Assert.That(() => handling.WaitAsync(TimeSpan.FromSeconds(5)))
                    .ThrowsNothing();
    }
}
