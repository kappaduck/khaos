// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Marshalling;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace KappaDuck.Khaos.Testing.Engine.Native;

internal static partial class SDLHints
{
    internal static void UseVideoDriver(string driver)
    {
        if (!SDL3.SetHintWithPriority(NativeNames.VideoDriver, driver, SDL_HintPriority.Override))
            throw new InvalidOperationException($"SDL refused the video driver hint '{driver}'.");
    }

    internal static void Forget(string name) => _ = SDL3.ResetHint(name);

    internal static void Reset(string name)
    {
        if (!SDL3.ResetHint(name))
            throw new InvalidOperationException($"SDL could not reset the hint {name}.");
    }

    internal static void Set(string name, string value)
    {
        if (!SDL3.SetHint(name, value))
            throw new InvalidOperationException($"SDL refused the hint {name} = '{value}'.");
    }

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetHint", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalUsing(typeof(BorrowedUtf8StringMarshaller))]
    internal static safe partial string? Get(string name);
}
