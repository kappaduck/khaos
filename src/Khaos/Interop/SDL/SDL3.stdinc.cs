// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL.Marshalling;

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    /// <safety>
    /// <paramref name="memory"/> must be null or memory SDL allocated that is not freed yet.
    /// Nothing uses <paramref name="memory"/> once this returns.
    /// </safety>
    internal static unsafe void Free<T>(T* memory) where T : unmanaged
    {
        if (memory is null)
            return;

        unsafe
        {
            NativeFree(memory);
        }
    }

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_getenv", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalUsing(typeof(BorrowedUtf8StringMarshaller))]
    internal static safe partial string? GetEnv(string name);

    /// <safety>
    /// <paramref name="memory"/> must be null or memory SDL allocated that is not freed yet.
    /// Nothing uses <paramref name="memory"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_free")]
    [UntypedBecause("SDL_free releases any allocation SDL handed out, whatever its element type")]
    private static unsafe partial void NativeFree(void* memory);
}
