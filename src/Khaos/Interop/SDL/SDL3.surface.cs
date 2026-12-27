// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    /// <safety>
    /// <paramref name="surface"/> must be null or a surface SDL created that is not destroyed yet.
    /// Nothing uses <paramref name="surface"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_DestroySurface")]
    internal static unsafe partial void DestroySurface(SDL_Surface* surface);
}
