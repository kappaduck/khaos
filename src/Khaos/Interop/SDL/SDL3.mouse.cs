// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    internal const uint PenMouseID = uint.MaxValue - 1;
    internal const uint TouchMouseID = uint.MaxValue;

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_CursorVisible")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool CursorVisible();

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetWindowRelativeMouseMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool GetWindowRelativeMouseMode(SDL_Window* window);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_HideCursor")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool HideCursor();

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetWindowRelativeMouseMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetWindowRelativeMouseMode(SDL_Window* window, [MarshalAs(UnmanagedType.U1)] bool enabled);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_ShowCursor")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool ShowCursor();
}
