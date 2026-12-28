// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Tests.Fixtures;

internal sealed class HostedGame : Game2D, IDisposable
{
    public HostedGame(Action<HostedGame> created, InjectedServices? injected = null, WindowReader? reader = null, SaveFile? save = null) : base("Hosted", 320, 180)
    {
        Injected = injected;
        Reader = reader;
        Save = save;

        created(this);
    }

    internal bool Disposed { get; private set; }

    internal int FixedSteps { get; private set; }

    internal InjectedServices? Injected { get; }

    internal WindowReader? Reader { get; }

    internal SaveFile? Save { get; }

    internal string? TitleAtShutdown { get; private set; }

    internal string? TitleAtStart { get; private set; }

    internal int? VSync { get; private set; }

    public void Dispose() => Disposed = true;

    protected internal override void Initialize() => TitleAtStart = Window.Title;

    protected internal override void FixedUpdate(in GameTime time) => FixedSteps++;

    protected internal override void Draw(Canvas canvas, in Frame frame)
    {
        VSync = SDLRender.ReadVSync(Window);
        Exit();
    }

    protected internal override void Shutdown() => TitleAtShutdown = Window.Title;
}
