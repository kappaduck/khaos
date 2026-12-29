// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Events.Internals;

internal sealed class NativeEventReader
{
    private readonly GamepadSeats _gamepads;
    private readonly Renderer _renderer;
    private readonly Window _window;

    private EventContext _context;

    internal NativeEventReader(Window window, Renderer renderer, GamepadSeats gamepads)
    {
        _window = window;
        _renderer = renderer;
        _gamepads = gamepads;

        UpdateContext();
    }

    internal bool TryRead(in SDL_Event native, out Event e)
    {
        if (ChangesContentScale(native.Type))
            UpdateContext();

        if (IsKeyRepeat(in native))
        {
            e = default;
            return false;
        }

        if (IsFromGamepad(native.Type))
        {
            if (_gamepads.TrySeat(in native, out int seat))
                return EventConverter.TryConvert(in native, _context with { Seat = seat }, out e);

            e = default;
            return false;
        }

        if (!HasPosition(native.Type))
            return EventConverter.TryConvert(in native, in _context, out e);

        SDL_Event inGameUnits = ToGameUnits(in native);
        return EventConverter.TryConvert(in inGameUnits, in _context, out e);
    }

    private static bool HasPosition(SDL_EventType type) => type
        is (>= SDL_EventType.MouseMotion and <= SDL_EventType.MouseWheel)
        or (>= SDL_EventType.FingerDown and <= SDL_EventType.FingerCanceled)
        or (>= SDL_EventType.DropFile and <= SDL_EventType.DropPosition)
        or (>= SDL_EventType.PenDown and <= SDL_EventType.PenAxis);

    private static bool ChangesContentScale(SDL_EventType type)
        => type is SDL_EventType.WindowResized or SDL_EventType.WindowPixelSizeChanged or SDL_EventType.WindowDisplayScaleChanged;

    private static bool IsFromGamepad(SDL_EventType type) => type is >= SDL_EventType.GamepadAxisMotion and <= SDL_EventType.GamepadRemoved;

    private static bool IsKeyRepeat(in SDL_Event native) => native.Type == SDL_EventType.KeyDown && native.Key.Repeat != 0;

    private static bool MovesLockedMouse(in SDL_Event native)
        => native.Type == SDL_EventType.MouseMotion && native.Motion.Which is not (0 or SDL3.PenMouseID or SDL3.TouchMouseID);

    private static SDL_Event WithMoveOf(in SDL_Event native, in SDL_MouseMotionEvent converted)
        => new(new SDL_MouseMotionEvent(converted.WindowID, converted.X, converted.Y, native.Motion.XRel, native.Motion.YRel));

    private void UpdateContext()
    {
        float pixelDensity = _window.PixelDensity;

        _renderer.UpdateScale(pixelDensity);
        _context = new EventContext(_window.ContentScale, pixelDensity);
    }

    private SDL_Event ToGameUnits(in SDL_Event native)
    {
        SDL_Event converted = native;
        _renderer.ToDrawUnits(ref converted);

        return MovesLockedMouse(in native) ? WithMoveOf(in native, in converted.Motion) : converted;
    }
}
