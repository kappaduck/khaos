// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL;
using System.Runtime.InteropServices;

namespace KappaDuck.Khaos.Testing.Engine.Native;

internal static partial class SDLVirtualJoystick
{
    /// <safety>
    /// <paramref name="description"/> must point to a description whose callbacks match SDL_VirtualJoystickDesc and
    /// whose userdata stays valid until the joystick is detached.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_AttachVirtualJoystick")]
    internal static unsafe partial uint Attach(SDLVirtualJoystickDescription* description);

    /// <safety>
    /// <paramref name="joystick"/> must be a joystick SDL opened that is not closed yet.
    /// Nothing uses <paramref name="joystick"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_CloseJoystick")]
    internal static unsafe partial void Close(void* joystick);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_DetachVirtualJoystick")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static safe partial bool Detach(uint id);

    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_OpenJoystick")]
    internal static safe partial void* Open(uint id);

    /// <safety>
    /// <paramref name="joystick"/> must be a joystick SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetJoystickPlayerIndex")]
    internal static unsafe partial int PlayerIndexOf(void* joystick);

    /// <safety>
    /// <paramref name="joystick"/> must be a virtual joystick SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetJoystickVirtualAxis")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetAxis(void* joystick, int axis, short value);

    /// <safety>
    /// <paramref name="joystick"/> must be a virtual joystick SDL opened that is not closed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetJoystickVirtualButton")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetButton(void* joystick, int button, [MarshalAs(UnmanagedType.U1)] bool down);
}
