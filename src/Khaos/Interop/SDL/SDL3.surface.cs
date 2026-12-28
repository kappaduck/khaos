// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_CreateSurface")]
    internal static safe partial SDL_Surface* CreateSurface(int width, int height, SDL_PixelFormat format);

    /// <safety>
    /// <paramref name="surface"/> must be null or a surface SDL created that is not destroyed yet.
    /// Nothing uses <paramref name="surface"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_DestroySurface")]
    internal static unsafe partial void DestroySurface(SDL_Surface* surface);

    /// <safety>
    /// <paramref name="surface"/> must be a surface SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_FillSurfaceRect")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool FillSurfaceRect(SDL_Surface* surface, in RectI rect, uint color);
}
