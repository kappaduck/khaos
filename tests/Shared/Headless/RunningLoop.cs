// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL.Primitives;

namespace KappaDuck.Khaos.Testing.Headless;

internal sealed class RunningLoop : IDisposable
{
    private readonly GameLoop _loop;
    private readonly GameRunner _runner;

    private RunningLoop(GameRunner runner)
    {
        _runner = runner;
        _loop = runner.Start();
    }

    public void Dispose() => _runner.End(_loop);

    internal static RunningLoop Start(EngineArguments arguments) => new(arguments.ToRunner());

    internal void Dispatch(in Event e) => _loop.Dispatch(in e);

    internal SDL_AppResult Iterate() => _loop.Iterate();

    internal void Receive(in SDL_Event native) => _loop.Receive(in native);
}
