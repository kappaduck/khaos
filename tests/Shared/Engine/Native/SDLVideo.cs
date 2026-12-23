// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using System.Runtime.InteropServices;

namespace KappaDuck.Khaos.Testing.Engine.Native;

internal static partial class SDLVideo
{
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_ScreenSaverEnabled")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool ScreenSaverEnabled();
}
