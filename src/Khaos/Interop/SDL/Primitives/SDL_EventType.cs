// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Interop.SDL.Primitives;

internal enum SDL_EventType : uint
{
    Quit = 0x100,
    DisplayAdded = 0x152,
    DisplayRemoved = 0x153,
    WindowShown = 0x202,
    WindowHidden = 0x203,
    WindowExposed = 0x204,
    WindowResized = 0x206,
    WindowPixelSizeChanged = 0x207,
    WindowMinimized = 0x209,
    WindowRestored = 0x20B,
    WindowMouseEnter = 0x20C,
    WindowMouseLeave = 0x20D,
    WindowFocusGained = 0x20E,
    WindowFocusLost = 0x20F,
    WindowDisplayChanged = 0x213,
    WindowDisplayScaleChanged = 0x214,
    WindowOccluded = 0x216,
    KeyDown = 0x300,
    KeyUp = 0x301,
    MouseMotion = 0x400,
    MouseButtonDown = 0x401,
    MouseButtonUp = 0x402,
    MouseWheel = 0x403,
    GamepadAxisMotion = 0x650,
    GamepadButtonDown = 0x651,
    GamepadButtonUp = 0x652,
    GamepadAdded = 0x653,
    GamepadRemoved = 0x654,
    FingerDown = 0x700,
    FingerCanceled = 0x703,
    DropFile = 0x1000,
    DropPosition = 0x1004,
    PenDown = 0x1302,
    PenAxis = 0x1307,
    RenderDeviceReset = 0x2001,
    RenderDeviceLost = 0x2002,
    User = 0x8000,
    Last = 0xFFFF
}
