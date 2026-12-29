// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Events.Internals;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using System.Numerics;

namespace KappaDuck.Khaos.Tests.Events;

internal sealed class EventConverterTests
{
    private const byte EastButton = 1;
    private const int EscapeScancode = 41;
    private const byte RightButton = 3;
    private const byte RightXAxis = 2;

    private static readonly EventContext _unscaled = new(1f, 1f);

    [Test]
    public async Task TryConvertShouldReturnFalseForATypeWithoutACase()
    {
        SDL_Event native = new(SDL_EventType.WindowPixelSizeChanged);

        bool converted = EventConverter.TryConvert(in native, in _unscaled, out _);

        await converted.Should().BeFalse();
    }

    [Test]
    public async Task TryConvertShouldReturnKeyPressedForAKeyDown()
    {
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyDown, EscapeScancode, 0));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is KeyPressed { Code: Scancode.Escape }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnKeyReleasedForAKeyUp()
    {
        SDL_Event native = new(new SDL_KeyboardEvent(SDL_EventType.KeyUp, EscapeScancode, 0));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is KeyReleased { Code: Scancode.Escape }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnQuitRequestedForAQuitEvent()
    {
        SDL_Event native = new(SDL_EventType.Quit);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is QuitRequested).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnTrueForATypeWithACase()
    {
        SDL_Event native = new(SDL_EventType.Quit);

        bool converted = EventConverter.TryConvert(in native, in _unscaled, out _);

        await converted.Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowFocusGainedForAFocusGainedEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowFocusGained);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is WindowFocusGained).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowFocusLostForAFocusLostEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowFocusLost);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is WindowFocusLost).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowMinimizedForAMinimizedEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowMinimized);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is WindowMinimized).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowResizedInLogicalUnits()
    {
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowResized, 1280, 720));
        EventContext context = new(2f, 1f);

        _ = EventConverter.TryConvert(in native, in context, out Event e);

        await (e is WindowResized { Size: var size } && size == new SizeI(640, 360)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowRestoredForARestoredEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowRestored);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is WindowRestored).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowPixelDensityChangedWithTheDensityOfTheContext()
    {
        SDL_Event native = new(SDL_EventType.WindowDisplayScaleChanged);
        EventContext context = new(1f, 2f);

        _ = EventConverter.TryConvert(in native, in context, out Event e);

        await (e is WindowPixelDensityChanged { PixelDensity: 2f }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowDisplayChangedWithTheScreenTheWindowMovedTo()
    {
        SDL_Event native = new(new SDL_WindowEvent(SDL_EventType.WindowDisplayChanged, 7, 0));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is WindowDisplayChanged { Display: var display } && display == new Display(7)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnDisplayAddedWithTheNewScreen()
    {
        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayAdded, 7));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is DisplayAdded { Display: var display } && display == new Display(7)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnDisplayRemovedWithTheScreenThatLeft()
    {
        SDL_Event native = new(new SDL_DisplayEvent(SDL_EventType.DisplayRemoved, 7));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is DisplayRemoved { Display: var display } && display == new Display(7)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseEnteredForAMouseEnterEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowMouseEnter);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseEntered).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseExitedForAMouseLeaveEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowMouseLeave);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseExited).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseMovedWithItsPosition()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(1, 200f, 100f, 6f, 3f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseMoved { Position: var position } && position == new Point(200f, 100f)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseMovedWithItsDelta()
    {
        SDL_Event native = new(new SDL_MouseMotionEvent(1, 200f, 100f, 6f, 3f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseMoved { Delta: var delta } && delta == new Vector2(6f, 3f)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseButtonPressedWithItsButton()
    {
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, 1, RightButton, 2, 200f, 100f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseButtonPressed { Button: MouseButton.Right }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseButtonPressedWithItsPosition()
    {
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, 1, RightButton, 2, 200f, 100f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseButtonPressed { Position: var position } && position == new Point(200f, 100f)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseButtonPressedWithItsClicks()
    {
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonDown, 1, RightButton, 2, 200f, 100f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseButtonPressed { Clicks: 2 }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseButtonReleasedWithItsButton()
    {
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonUp, 1, RightButton, 1, 200f, 100f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseButtonReleased { Button: MouseButton.Right }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseButtonReleasedWithItsPosition()
    {
        SDL_Event native = new(new SDL_MouseButtonEvent(SDL_EventType.MouseButtonUp, 1, RightButton, 1, 200f, 100f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseButtonReleased { Position: var position } && position == new Point(200f, 100f)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseWheelScrolledWithItsDelta()
    {
        SDL_Event native = new(new SDL_MouseWheelEvent(1, 0f, -1f, 200f, 100f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseWheelScrolled { Delta: var delta } && delta == new Vector2(0f, -1f)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseWheelScrolledWithThePositionOfTheMouse()
    {
        SDL_Event native = new(new SDL_MouseWheelEvent(1, 0f, -1f, 200f, 100f));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseWheelScrolled { Position: var position } && position == new Point(200f, 100f)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnMouseWheelScrolledWithItsDeltaTurnedBackWhenFlipped()
    {
        SDL_Event native = new(new SDL_MouseWheelEvent(1, 2f, -1f, 200f, 100f, SDL_MouseWheelDirection.Flipped));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is MouseWheelScrolled { Delta: var delta } && delta == new Vector2(-2f, 1f)).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadConnectedWithItsSeat()
    {
        SDL_Event native = new(new SDL_GamepadDeviceEvent(SDL_EventType.GamepadAdded, 7));
        EventContext context = new(1f, 1f) { Seat = 2 };

        _ = EventConverter.TryConvert(in native, in context, out Event e);

        await (e is GamepadConnected { Seat: 2 }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadDisconnectedWithItsSeat()
    {
        SDL_Event native = new(new SDL_GamepadDeviceEvent(SDL_EventType.GamepadRemoved, 7));
        EventContext context = new(1f, 1f) { Seat = 2 };

        _ = EventConverter.TryConvert(in native, in context, out Event e);

        await (e is GamepadDisconnected { Seat: 2 }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadButtonPressedWithItsSeat()
    {
        SDL_Event native = new(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonDown, 7, EastButton));
        EventContext context = new(1f, 1f) { Seat = 1 };

        _ = EventConverter.TryConvert(in native, in context, out Event e);

        await (e is GamepadButtonPressed { Seat: 1 }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadButtonPressedWithItsButton()
    {
        SDL_Event native = new(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonDown, 1, EastButton));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is GamepadButtonPressed { Button: GamepadButton.East }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadButtonReleasedWithItsSeat()
    {
        SDL_Event native = new(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonUp, 7, EastButton));
        EventContext context = new(1f, 1f) { Seat = 1 };

        _ = EventConverter.TryConvert(in native, in context, out Event e);

        await (e is GamepadButtonReleased { Seat: 1 }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadButtonReleasedWithItsButton()
    {
        SDL_Event native = new(new SDL_GamepadButtonEvent(SDL_EventType.GamepadButtonUp, 1, EastButton));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is GamepadButtonReleased { Button: GamepadButton.East }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadAxisMovedWithItsSeat()
    {
        SDL_Event native = new(new SDL_GamepadAxisEvent(7, RightXAxis, 32767));
        EventContext context = new(1f, 1f) { Seat = 3 };

        _ = EventConverter.TryConvert(in native, in context, out Event e);

        await (e is GamepadAxisMoved { Seat: 3 }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadAxisMovedWithItsAxis()
    {
        SDL_Event native = new(new SDL_GamepadAxisEvent(3, RightXAxis, 32767));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is GamepadAxisMoved { Axis: GamepadAxis.RightX }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadAxisMovedWithOneForAStickPushedAllTheWayRight()
    {
        SDL_Event native = new(new SDL_GamepadAxisEvent(3, RightXAxis, 32767));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is GamepadAxisMoved { Value: 1f }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadAxisMovedWithMinusOneForAStickPushedAllTheWayLeft()
    {
        SDL_Event native = new(new SDL_GamepadAxisEvent(3, RightXAxis, -32768));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is GamepadAxisMoved { Value: -1f }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnGamepadAxisMovedWithZeroForAStickAtRest()
    {
        SDL_Event native = new(new SDL_GamepadAxisEvent(3, RightXAxis, 0));

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is GamepadAxisMoved { Value: 0f }).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowHiddenForAHiddenEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowHidden);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is WindowHidden).Should().BeTrue();
    }

    [Test]
    public async Task TryConvertShouldReturnWindowShownForAShownEvent()
    {
        SDL_Event native = new(SDL_EventType.WindowShown);

        _ = EventConverter.TryConvert(in native, in _unscaled, out Event e);

        await (e is WindowShown).Should().BeTrue();
    }
}
