// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL.Marshalling;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetCurrentDisplayMode")]
    internal static safe partial SDL_DisplayMode* GetCurrentDisplayMode(uint display);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetCurrentVideoDriver")]
    [return: MarshalUsing(typeof(BorrowedUtf8StringMarshaller))]
    internal static safe partial string? GetCurrentVideoDriver();

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetDisplayBounds")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool GetDisplayBounds(uint display, out RectI bounds);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetDisplayContentScale")]
    internal static safe partial float GetDisplayContentScale(uint display);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetDisplayName")]
    internal static safe partial byte* GetDisplayName(uint display);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetDisplays")]
    [return: MarshalUsing(typeof(OwnedBufferMarshaller<,>), CountElementName = nameof(count))]
    internal static safe partial OwnedBuffer<uint> GetDisplays(out int count);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetDisplayUsableBounds")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool GetDisplayUsableBounds(uint display, out RectI bounds);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetPrimaryDisplay")]
    internal static safe partial uint GetPrimaryDisplay();
}
