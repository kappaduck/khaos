// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Testing.Engine;

internal sealed class TestGraphics : IDisposable
{
    private readonly NativeSession _session = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });

    internal TestGraphics()
    {
        Window.Open(null, new WindowOptions { Title = "Rubber Duck!", Width = 640, Height = 360 });
        Renderer = Renderer.Create(Window, VSync.Disabled, RenderDriver.Auto, NullLogger<Renderer>.Instance, NullLogger.Instance);
    }

    internal Renderer Renderer { get; }

    internal Window Window { get; } = new();

    public void Dispose()
    {
        Renderer.Dispose();
        Window.Close();

        _session.Dispose();
    }

    internal Canvas CreateCanvas(Color background)
    {
        Canvas canvas = new(Renderer);
        canvas.Clear(background);

        return canvas;
    }
}
