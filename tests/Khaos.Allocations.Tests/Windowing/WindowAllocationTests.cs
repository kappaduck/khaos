// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Allocations.Tests.Windowing;

[NotInParallel(Sequential.Engine)]
internal sealed class WindowAllocationTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };
    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();

    public WindowAllocationTests()
    {
        _window.Open(null, _options);
    }

    public void Dispose()
    {
        _window.Close();
        _session.Dispose();
    }

    [Test]
    public async Task CanMoveShouldNotAllocate()
    {
        long allocated = Allocated.By(_window, static window => _ = window.CanMove);

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task SetTitleShouldNotAllocateFromASpan()
    {
        long allocated = Allocated.By(_window, static window => window.SetTitle("Rubber Duck! - Level 2".AsSpan()));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task SetTitleShouldNotAllocateFromAnInterpolatedString()
    {
        const int frame = 1234;

        long allocated = Allocated.By((window: _window, frame), static state => state.window.SetTitle($"Frame {state.frame}"));

        await allocated.Should().BeZero();
    }

    [Test]
    public async Task SizeShouldNotAllocate()
    {
        long allocated = Allocated.By(_window, static window => _ = window.Size);

        await allocated.Should().BeZero();
    }
}
