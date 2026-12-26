// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    /// <safety>
    /// <paramref name="argv"/> must be null, or point to <paramref name="argc"/> null-terminated strings followed by a
    /// null.
    /// <paramref name="appInit"/>, <paramref name="appIterate"/>, <paramref name="appEvent"/> and
    /// <paramref name="appQuit"/> must match SDL_AppInit_func, SDL_AppIterate_func, SDL_AppEvent_func and
    /// SDL_AppQuit_func.
    /// <paramref name="appInit"/> must store a handle or leave the state empty, and only <paramref name="appQuit"/> may
    /// free it.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_EnterAppMainCallbacks")]
    internal static unsafe partial int EnterAppMainCallbacks(int argc, byte** argv,
        delegate* unmanaged<GCHandle<KhaosEngine>*, int, byte**, SDL_AppResult> appInit,
        delegate* unmanaged<GCHandle<KhaosEngine>, SDL_AppResult> appIterate,
        delegate* unmanaged<GCHandle<KhaosEngine>, SDL_Event*, SDL_AppResult> appEvent,
        delegate* unmanaged<GCHandle<KhaosEngine>, SDL_AppResult, void> appQuit);
}
