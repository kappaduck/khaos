// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos;

/// <summary>
/// The base class of a 2D game. Derive from it and write what your game does, and Khaos calls each method at the right
/// time.
/// </summary>
/// <remarks>
/// The size of a game is in units. Its window opens at that size, and Khaos scales the game when the window changes.
/// </remarks>
public abstract class Game2D
{
    private readonly string? _title;

    private InputDevices? _input;

    /// <summary>
    /// Creates a game of this size, with its own name as the title of the window.
    /// </summary>
    /// <param name="width">The width of the game, in units.</param>
    /// <param name="height">The height of the game, in units.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="width"/> or <paramref name="height"/> is less than 1.
    /// </exception>
    protected Game2D(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Size = new SizeI(width, height);
    }

    /// <summary>
    /// Creates a game of this size, with this title for the window.
    /// </summary>
    /// <param name="title">The title of the window.</param>
    /// <param name="width">The width of the game, in units.</param>
    /// <param name="height">The height of the game, in units.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="width"/> or <paramref name="height"/> is less than 1.
    /// </exception>
    protected Game2D(string title, int width, int height) : this(width, height)
        => _title = title;

    /// <summary>
    /// The actions of your game, such as <c>Actions.Jump</c>, from the keyboard, the mouse and every gamepad.
    /// </summary>
    /// <remarks>
    /// Declare them with <see cref="InputActionsAttribute"/>. When several people play together, read each one from
    /// <see cref="Players"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public InputActions Actions
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// The files of your game, to load with <c>Assets.Load(Assets.Sprites.Duck)</c>.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public AssetLibrary Assets
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// The color behind everything your game draws. Black by default.
    /// </summary>
    /// <remarks>
    /// The bars around the game have their own color, <see cref="GraphicsOptions.LetterboxColor"/>.
    /// </remarks>
    public Color Background { get; protected set; } = Color.Black;

    /// <summary>
    /// The whole game as a rectangle, from (0, 0) to its size. It stays the same when the window changes.
    /// </summary>
    public Rect Bounds => new(0f, 0f, Size.Width, Size.Height);

    /// <summary>
    /// The clock of the game, to slow it down or freeze it.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public GameClock Clock
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// The gamepads, with their buttons, their sticks and their rumble.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public GamepadSeats Gamepads
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// The keyboard, to know which keys are down.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public Keyboard Keyboard
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// The mouse, with its position, its buttons and its wheel.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public Mouse Mouse
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// Each player, with their own actions and gamepad, for a game that several people play together. A place without a
    /// player is in the list too.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public ReadOnlySpan<PlayerInput> Players => _input is null ? throw NotReady() : _input.Players;

    /// <summary>
    /// The window of the game.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The game is still being created. Use it from <see cref="Initialize"/> on.
    /// </exception>
    public Window Window
    {
        get => field ?? throw NotReady();
        private set;
    }

    internal bool ExitRequested { get; private set; }

    internal SizeI Size { get; }

    /// <summary>
    /// Closes the game at the end of the frame.
    /// </summary>
    public void Exit() => ExitRequested = true;

    internal void ApplyTo(WindowOptions options)
    {
        if (_title is not null)
            options.Title = _title;

        options.Width = Size.Width;
        options.Height = Size.Height;
    }

    internal void Attach(GameContext context)
    {
        _input = context.Input;

        Assets = context.Assets;
        Clock = context.Clock;
        Window = context.Window;

        Actions = _input.Actions;
        Gamepads = _input.Gamepads;
        Keyboard = _input.Keyboard;
        Mouse = _input.Mouse;
    }

    internal void Reset() => ExitRequested = false;

    /// <summary>
    /// Draws the picture. It runs once per frame, last.
    /// </summary>
    /// <param name="canvas">What to draw on.</param>
    /// <param name="frame">The time of the frame, and how far it is between two fixed steps.</param>
    protected internal abstract void Draw(Canvas canvas, Frame frame);

    /// <summary>
    /// Moves the game forward by one step. It runs 60 times per second by default, on every computer.
    /// </summary>
    /// <param name="time">The time of the step. Its <see cref="GameTime.Delta"/> is always the same.</param>
    protected internal virtual void FixedUpdate(GameTime time)
    {
    }

    /// <summary>
    /// Prepares the game, such as loading its images. It runs once, before the first frame.
    /// </summary>
    protected internal virtual void Initialize()
    {
    }

    /// <summary>
    /// Reacts to something that just happened, such as a key that goes down. It runs once for each event.
    /// </summary>
    /// <param name="e">
    /// What happened. Use a <see langword="switch"/> or <see langword="is"/> to know which event it is.
    /// </param>
    protected internal virtual void OnEvent(Event e)
    {
    }

    /// <summary>
    /// Decides what to do when the player asks to close the game. By default, it calls <see cref="Exit"/>.
    /// </summary>
    /// <remarks>
    /// Override it to ask first, such as "Save before quitting?", then call <see cref="Exit"/> when the player agrees.
    /// </remarks>
    protected internal virtual void OnQuitRequested() => Exit();

    /// <summary>
    /// Ends the game, such as saving the settings of the player. It runs once, while the window is still open.
    /// </summary>
    protected internal virtual void Shutdown()
    {
    }

    /// <summary>
    /// Updates what only changes the look of the game, such as an animation. It runs once per frame, after the fixed
    /// steps.
    /// </summary>
    /// <param name="time">
    /// The time of the frame. Its <see cref="GameTime.Delta"/> is the time since the last one.
    /// </param>
    protected internal virtual void Update(GameTime time)
    {
    }

    private static InvalidOperationException NotReady([CallerMemberName] string name = "")
        => new($"The game is still being created, so {name} is not ready yet. Use it from Initialize or later.");
}
