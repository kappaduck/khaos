// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Allocations.Tests.Graphics.Rendering;

[NotInParallel(Sequential.Engine)]
internal sealed class RendererAllocationTests : IDisposable
{
    private readonly WindowOptions _options = new() { Title = "Rubber Duck!", Width = 640, Height = 360 };

    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
    private readonly Window _window = new();
    private readonly Renderer _renderer;

    public RendererAllocationTests()
    {
        _window.Open(null, _options);
        _renderer = Renderer.Create(_window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
    }

    public void Dispose()
    {
        _renderer.Dispose();
        _window.Close();
        _session.Dispose();
    }

    [Test]
    public async Task FollowTheWindowShouldNotAllocateWhenTheGameIsScaled()
    {
        _renderer.UseGameSize(new SizeI(320, 240), Scaling.Letterbox, Color.Black);

        long allocated = Allocated.By(_renderer, static renderer => renderer.FollowTheWindow(1f));

        await allocated.Should().BeZero();
    }
}
