// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using System.Runtime.InteropServices;

namespace KappaDuck.Khaos.Testing.Engine.Native;

internal static partial class SDLVideo
{
    internal const uint UnpluggedDisplayId = uint.MaxValue;

    internal static uint IdOf(Window window)
    {
        unsafe
        {
            return SDL3.ThrowIfZero(GetWindowID(window.Handle));
        }
    }

    internal static SizeI MaximumSizeOf(Window window)
    {
        unsafe
        {
            SDL3.ThrowIfFailed(GetWindowMaximumSize(window.Handle, out int width, out int height));
            return new SizeI(width, height);
        }
    }

    internal static SizeI MinimumSizeOf(Window window)
    {
        unsafe
        {
            SDL3.ThrowIfFailed(GetWindowMinimumSize(window.Handle, out int width, out int height));
            return new SizeI(width, height);
        }
    }

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_ScreenSaverEnabled")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool ScreenSaverEnabled();

    /// <summary>
    /// Waits until the window system has applied the changes made to the window. X11 and Wayland apply them later.
    /// </summary>
    internal static void Sync(Window window)
    {
        unsafe
        {
            _ = SyncWindow(window.Handle);
        }
    }

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetWindowID")]
    private static unsafe partial uint GetWindowID(SDL_Window* window);

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetWindowMaximumSize")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetWindowMaximumSize(SDL_Window* window, out int width, out int height);

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetWindowMinimumSize")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetWindowMinimumSize(SDL_Window* window, out int width, out int height);

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SyncWindow")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool SyncWindow(SDL_Window* window);
}
