// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input.Gamepads;
using System.Numerics;

namespace KappaDuck.Khaos.Input;

/// <summary>
/// One seat for a gamepad, with its buttons, its sticks, its triggers and its rumble.
/// </summary>
/// <remarks>
/// Read it in <see cref="Game2D.FixedUpdate"/>, <see cref="Game2D.Update"/> or <see cref="Game2D.Draw"/>. A seat is
/// there for the whole game, so you can keep it. When it is empty, no button is down and the sticks are in the middle.
/// </remarks>
public sealed class Gamepad
{
    private const int FaceButtons = 4;
    private const int LastButton = 31;

    private readonly GamepadButtonLabel[] _labels = new GamepadButtonLabel[FaceButtons];

    private SDL_Gamepad* _handle;
    private CurrentRumble _rumble;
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
    /// Whether the gamepad can shake.
    /// </summary>
    public bool CanRumble { get; private set; }

    /// <summary>
    /// Whether the triggers of the gamepad can shake. Few of them can.
    /// </summary>
    public bool CanRumbleTriggers { get; private set; }

    /// <summary>
    /// Whether there is a gamepad in this seat.
    /// </summary>
    public bool Connected { get; private set; }

    /// <summary>
    /// How far a stick must move before it counts, from 0 to 0.95. 0.15 by default.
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
    /// Whether the gamepad has a light that <see cref="SetLight"/> can change, such as the one of a PlayStation
    /// gamepad.
    /// </summary>
    public bool HasLight { get; private set; }

    /// <summary>
    /// Where the left stick is, from -1 to 1. X is positive to the right, and Y is positive down, as on the screen.
    /// </summary>
    /// <remarks>
    /// It is 0 inside of the <see cref="DeadZone"/>.
    /// </remarks>
    public Vector2 LeftStick => RadialDeadZone.Apply(_leftStick, DeadZone);

    /// <summary>
    /// How far the left trigger is pressed, from 0 to 1.
    /// </summary>
    public float LeftTrigger { get; private set; }

    /// <summary>
    /// The name of the gamepad, such as "DualSense Wireless Controller". Empty when the seat is.
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Where the right stick is, from -1 to 1. X is positive to the right, and Y is positive down, as on the screen.
    /// </summary>
    /// <remarks>
    /// It is 0 inside of the <see cref="DeadZone"/>.
    /// </remarks>
    public Vector2 RightStick => RadialDeadZone.Apply(_rightStick, DeadZone);

    /// <summary>
    /// How far the right trigger is pressed, from 0 to 1.
    /// </summary>
    public float RightTrigger { get; private set; }

    /// <summary>
    /// How strong the gamepad shakes, from 0, which is not at all, to 1, the default. Let the player choose it.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The value is below 0, above 1 or not a number.</exception>
    public float RumbleStrength
    {
        get;
        set
        {
            if (float.IsNaN(value) || value is < 0f or > 1f)
                throw new ArgumentOutOfRangeException(nameof(value), value, "The strength of the rumble goes from 0 to 1.");

            field = value;
            _rumble.SendAgain();
        }
    } = 1f;

    /// <summary>
    /// The number of the seat, from 0, as in <see cref="Game2D.Gamepads"/>.
    /// </summary>
    public int Seat { get; }

    /// <summary>
    /// Gives what is printed on one of the four face buttons, to show the right one to the player.
    /// </summary>
    /// <param name="button">The button to read.</param>
    /// <returns>
    /// What is printed, or <see cref="GamepadButtonLabel.Unknown"/> for another button or an empty seat.
    /// </returns>
    public GamepadButtonLabel GetLabel(GamepadButton button)
        => (int)button is >= 0 and < FaceButtons ? _labels[(int)button] : GamepadButtonLabel.Unknown;

    /// <summary>
    /// Checks whether the button is down.
    /// </summary>
    /// <param name="button">The button to check.</param>
    /// <returns><see langword="true"/> while the player holds it.</returns>
    public bool IsDown(GamepadButton button) => (_down & MaskOf(button)) != 0;

    /// <summary>
    /// Shakes the gamepad, when it can.
    /// </summary>
    /// <param name="strong">How strong the big motor is, from 0 to 1. It feels deep.</param>
    /// <param name="weak">How strong the small motor is, from 0 to 1. It feels like a buzz.</param>
    /// <param name="duration">How long the gamepad shakes.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="duration"/> is negative.</exception>
    public void Rumble(float strong, float weak, TimeSpan duration)
        => Rumble(RumbleEffect.Constant(strong, weak, duration));

    /// <summary>
    /// Shakes the gamepad with an effect, when it can. The effect takes the place of the one that plays.
    /// </summary>
    /// <param name="effect">The effect to play.</param>
    public void Rumble(RumbleEffect effect)
    {
        GameThread.ThrowIfNotCurrent();

        if (!CanRumble)
            return;

        _rumble.Start(in effect);
        AdvanceRumble(0f);
    }

    /// <summary>
    /// Shakes the triggers of the gamepad, when they can. It lasts about a minute at most.
    /// </summary>
    /// <param name="left">How strong the left trigger shakes, from 0 to 1.</param>
    /// <param name="right">How strong the right trigger shakes, from 0 to 1.</param>
    /// <param name="duration">How long the triggers shake.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="duration"/> is negative.</exception>
    public void RumbleTriggers(float left, float right, TimeSpan duration)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero);
        GameThread.ThrowIfNotCurrent();

        if (CanRumbleTriggers)
            DriveTriggers(MotorCommand.For(new MotorStrengths(left, right), duration));
    }

    /// <summary>
    /// Changes the color of the light of the gamepad, when it has one.
    /// </summary>
    /// <remarks>
    /// The seat keeps the color for the next gamepad. Without this call, each seat has a color of its own.
    /// </remarks>
    /// <param name="color">The color of the light. Its transparency does not count.</param>
    public void SetLight(Color color)
    {
        GameThread.ThrowIfNotCurrent();

        _light = color;

        if (HasLight)
            DriveLight(color);
    }

    /// <summary>
    /// Stops the gamepad and its triggers from shaking.
    /// </summary>
    public void StopRumble()
    {
        GameThread.ThrowIfNotCurrent();

        _rumble.Stop();
        StopMotors();
    }

    /// <summary>
    /// Describes the gamepad for the logs, such as <c>Gamepad #0 DualSense Wireless Controller</c>.
    /// </summary>
    /// <returns>The seat and the name, or that the seat is empty.</returns>
    public override string ToString() => Connected ? $"Gamepad #{Seat} {Name}" : $"Gamepad #{Seat}, empty";

    /// <summary>
    /// Checks whether the button just went down.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <param name="button">The button to check.</param>
    /// <returns><see langword="true"/> once for each press.</returns>
    public bool WasPressed(GamepadButton button) => ((_inStep ? _pressedInStep : _pressedInFrame) & MaskOf(button)) != 0;

    /// <summary>
    /// Checks whether the button just went up.
    /// </summary>
    /// <remarks>
    /// In <see cref="Game2D.FixedUpdate"/>, it counts since the last step, and elsewhere since the last frame.
    /// </remarks>
    /// <param name="button">The button to check.</param>
    /// <returns><see langword="true"/> once for each release.</returns>
    public bool WasReleased(GamepadButton button) => ((_inStep ? _releasedInStep : _releasedInFrame) & MaskOf(button)) != 0;

    internal void AdvanceRumble(float seconds)
    {
        if (_rumble.TryAdvance(seconds, out MotorCommand command))
            DriveMotors(command);
    }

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

            CanRumble = SDL3.GetBooleanProperty(properties, SDL3.GamepadCapRumble, false);
            CanRumbleTriggers = SDL3.GetBooleanProperty(properties, SDL3.GamepadCapTriggerRumble, false);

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

        _rumble.Stop();
        CanRumble = false;
        CanRumbleTriggers = false;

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

    internal void PauseRumble()
    {
        _rumble.SendAgain();
        StopMotors();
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
        unsafe
        {
            _ = SDL3.SetGamepadLED(_handle, color.R, color.G, color.B);
        }
    }

    private void DriveMotors(MotorCommand command)
    {
        MotorCommand scaled = command.ScaledBy(RumbleStrength);

        unsafe
        {
            _ = SDL3.RumbleGamepad(_handle, scaled.Strong, scaled.Weak, scaled.Milliseconds);
        }
    }

    private void DriveTriggers(MotorCommand command)
    {
        MotorCommand scaled = command.ScaledBy(RumbleStrength);

        unsafe
        {
            _ = SDL3.RumbleGamepadTriggers(_handle, scaled.Strong, scaled.Weak, scaled.Milliseconds);
        }
    }

    private void StopMotors()
    {
        if (CanRumble)
            DriveMotors(MotorCommand.Stop);

        if (CanRumbleTriggers)
            DriveTriggers(MotorCommand.Stop);
    }

    private static uint MaskOf(GamepadButton button) => (int)button is >= 0 and <= LastButton ? 1u << (int)button : 0;
}
