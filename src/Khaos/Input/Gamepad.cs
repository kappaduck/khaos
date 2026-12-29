// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// A seat for a gamepad: which buttons are held, where the sticks and the triggers are, and what went down or up since
/// the last frame.
/// </summary>
/// <remarks>
/// Read it from <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>. A seat lasts
/// for the whole game, so a game can keep it. While no gamepad sits in it, <see cref="Connected"/> is
/// <see langword="false"/>, no button is held and the sticks are at rest.
/// </remarks>
public sealed class Gamepad
{
    private const int FaceButtons = 4;
    private const int LastButton = 31;

    private readonly GamepadButtonLabel[] _labels = new GamepadButtonLabel[FaceButtons];

    private SDL_Gamepad* _handle;
    private Color? _light;
    private uint _down;
    private Vector2 _leftStick;
    private Vector2 _rightStick;

    private bool _inStep;
    private uint _pressedInFrame;
    private uint _releasedInFrame;
    private uint _pressedInStep;
    private uint _releasedInStep;

    internal Gamepad(int seat) => Seat = seat;

    /// <summary>
    /// Gets a value indicating whether a gamepad sits in this seat right now.
    /// </summary>
    public bool Connected { get; private set; }

    /// <summary>
    /// Gets or sets how far a stick must move from its center before it counts, from 0 to 0.95. It is 0.15 by default.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is below 0, above 0.95 or not a number.</exception>
    public float DeadZone
    {
        get;
        set
        {
            if (float.IsNaN(value) || value is < 0f or > RadialDeadZone.Largest)
                throw new ArgumentOutOfRangeException(nameof(value), value, "The dead zone goes from 0 to 0.95.");

            field = value;
        }
    } = RadialDeadZone.Default;

    /// <summary>
    /// Gets a value indicating whether the gamepad in this seat has a light that takes a color, so <see cref="SetLight"/>
    /// can change it. The ones of PlayStation have one since the PlayStation 4.
    /// </summary>
    public bool HasLight { get; private set; }

    /// <summary>
    /// Gets where the left stick is, each direction from -1 to 1, with the dead zone removed. X is positive to the
    /// right and Y is positive downward, as on the screen.
    /// </summary>
    public Vector2 LeftStick => RadialDeadZone.Apply(_leftStick, DeadZone);

    /// <summary>
    /// Gets how far the left trigger is pressed, from 0 to 1.
    /// </summary>
    public float LeftTrigger { get; private set; }

    /// <summary>
    /// Gets the name of the gamepad in this seat, such as "DualSense Wireless Controller". It is empty while the seat is.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Gets where the right stick is, each direction from -1 to 1, with the dead zone removed. X is positive to the
    /// right and Y is positive downward, as on the screen.
    /// </summary>
    public Vector2 RightStick => RadialDeadZone.Apply(_rightStick, DeadZone);

    /// <summary>
    /// Gets how far the right trigger is pressed, from 0 to 1.
    /// </summary>
    public float RightTrigger { get; private set; }

    /// <summary>
    /// Gets the number of the seat, from 0. It is where this gamepad sits in <see cref="Game2D.Gamepads"/>.
    /// </summary>
    public int Seat { get; }

    /// <summary>
    /// Tells what is printed on a face button of the gamepad in this seat, to show the right prompt to the player.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns>
    /// The label of the button, or <see cref="GamepadButtonLabel.Unknown"/> for a button that is not a face button, or
    /// while the seat is empty.
    /// </returns>
    public GamepadButtonLabel GetLabel(GamepadButton button)
        => (int)button is >= 0 and < FaceButtons ? _labels[(int)button] : GamepadButtonLabel.Unknown;

    /// <summary>
    /// Tells whether the button is held down right now.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns><see langword="true"/> while the player holds the button.</returns>
    public bool IsDown(GamepadButton button) => (_down & MaskOf(button)) != 0;

    /// <summary>
    /// Changes the color of the light of the gamepad. It does nothing on a gamepad without one.
    /// </summary>
    /// <remarks>
    /// The seat keeps the color, so a gamepad that takes it later has it too. Until the game sets one, each seat has its own.
    /// </remarks>
    /// <param name="color">The color of the light. Its transparency is ignored.</param>
    public void SetLight(Color color)
    {
        _light = color;

        if (HasLight)
            DriveLight(color);
    }

    /// <summary>
    /// Describes the gamepad for the debugger and the logs, such as <c>Gamepad #0 DualSense Wireless Controller</c>.
    /// </summary>
    /// <returns>Its seat and its name, or whether the seat is empty.</returns>
    public override string ToString() => Connected ? $"Gamepad #{Seat} {Name}" : $"Gamepad #{Seat}, empty";

    /// <summary>
    /// Tells whether the button went down since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>. It is true once per press, even when the button is already up again.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns><see langword="true"/> once for each press of the button.</returns>
    public bool WasPressed(GamepadButton button) => ((_inStep ? _pressedInStep : _pressedInFrame) & MaskOf(button)) != 0;

    /// <summary>
    /// Tells whether the button went up since the last frame, or since the last fixed step in
    /// <see cref="Game2D.FixedUpdate"/>.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns><see langword="true"/> once for each release of the button.</returns>
    public bool WasReleased(GamepadButton button) => ((_inStep ? _releasedInStep : _releasedInFrame) & MaskOf(button)) != 0;

    /// <safety>
    /// <paramref name="handle"/> must be a gamepad SDL opened that is not closed yet.
    /// This seat becomes its only owner and closes it in Detach: nothing else closes it.
    /// </safety>
    internal unsafe void Attach(SDL_Gamepad* handle)
    {
        _handle = handle;

        unsafe
        {
            _ = SDL3.SetGamepadPlayerIndex(handle, Seat);
            uint properties = SDL3.GetGamepadProperties(handle);

            HasLight = SDL3.GetBooleanProperty(properties, SDL3.GamepadCapRgbLed, false);
            Name = SDL3.GetGamepadName(handle) ?? string.Empty;

            for (int button = 0; button < FaceButtons; button++)
                _labels[button] = (GamepadButtonLabel)SDL3.GetGamepadButtonLabel(handle, button);
        }

        if (HasLight && _light is { } color)
            DriveLight(color);
    }

    internal void BeginStep() => _inStep = true;

    internal void Connect() => Connected = true;

    internal void Detach()
    {
        if (_handle is null)
            return;

        unsafe
        {
            SDL3.CloseGamepad(_handle);
        }

        _handle = null;
        HasLight = false;
        Name = string.Empty;

        Array.Clear(_labels);
    }

    internal void Disconnect()
    {
        Connected = false;

        _down = 0;
        _leftStick = Vector2.Zero;
        _rightStick = Vector2.Zero;

        LeftTrigger = 0f;
        RightTrigger = 0f;
    }

    internal void EndFrame()
    {
        _pressedInFrame = 0;
        _releasedInFrame = 0;
    }

    internal void EndStep()
    {
        _inStep = false;

        _pressedInStep = 0;
        _releasedInStep = 0;
    }

    internal void ForgetPresses()
    {
        _pressedInFrame = 0;
        _pressedInStep = 0;
    }

    internal void Move(GamepadAxis axis, float value)
    {
        switch (axis)
        {
            case GamepadAxis.LeftX:
                _leftStick.X = value;
                break;

            case GamepadAxis.LeftY:
                _leftStick.Y = value;
                break;

            case GamepadAxis.RightX:
                _rightStick.X = value;
                break;

            case GamepadAxis.RightY:
                _rightStick.Y = value;
                break;

            case GamepadAxis.LeftTrigger:
                LeftTrigger = value;
                break;

            case GamepadAxis.RightTrigger:
                RightTrigger = value;
                break;
        }
    }

    internal void Press(GamepadButton button)
    {
        uint mask = MaskOf(button);

        _down |= mask;
        _pressedInFrame |= mask;
        _pressedInStep |= mask;
    }

    internal void Release(GamepadButton button)
    {
        uint mask = MaskOf(button);

        _down &= ~mask;
        _releasedInFrame |= mask;
        _releasedInStep |= mask;
    }

    private void DriveLight(Color color)
    {
        GameThread.ThrowIfNotCurrent();

        unsafe
        {
            _ = SDL3.SetGamepadLED(_handle, color.R, color.G, color.B);
        }
    }

    private static uint MaskOf(GamepadButton button) => (int)button is >= 0 and <= LastButton ? 1u << (int)button : 0;
}
