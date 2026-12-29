// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Allocations.Tests.Graphics.Rendering;

[NotInParallel(Sequential.Engine)]
internal sealed class RendererAllocationTests : IDisposable
{
    private readonly TestGraphics _graphics = new();
    private readonly Renderer _renderer;

    public RendererAllocationTests()
    {
        _renderer = _graphics.Renderer;
    }

    public void Dispose() => _graphics.Dispose();

    [Test]
    public async Task FollowTheWindowShouldNotAllocateWhenTheGameIsScaled()
    {
        _renderer.UseGameSize(new SizeI(320, 240), Scaling.Letterbox, Color.Black);

        long allocated = Allocated.By(_renderer, static renderer => renderer.UpdateScale(1f));

        await allocated.Should().BeZero();
    }
}
