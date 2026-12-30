// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Events;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos;

/// <summary>
/// The base class of a 2D game: Khaos opens its window, then calls its methods once per frame.
/// </summary>
/// <remarks>
/// Its constructor gives the size of the game in units. The window opens at that size unless the window options say
/// otherwise, and Khaos scales the game to the window.
/// </remarks>
public abstract class Game2D
{
    private readonly string? _title;

    private InputDevices? _input;

    /// <summary>
    /// Creates a game of this size, with the name of the game as the title of its window.
    /// </summary>
    /// <param name="width">The width of the game, in units.</param>
    /// <param name="height">The height of the game, in units.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width"/> or <paramref name="height"/> is less than 1.</exception>
    protected Game2D(int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);

        Size = new SizeI(width, height);
    }

    /// <summary>
    /// Creates a game of this size, whose window has this title.
    /// </summary>
    /// <param name="title">The title of the window. The game keeps its own name, set by <c>Product</c> in its project file.</param>
    /// <param name="width">The width of the game, in units.</param>
    /// <param name="height">The height of the game, in units.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width"/> or <paramref name="height"/> is less than 1.</exception>
    protected Game2D(string title, int width, int height) : this(width, height)
        => _title = title;

    /// <summary>
    /// Gets the input actions of the game, such as <c>Actions.Jump</c>, read from the keyboard, the mouse and every
    /// gamepad. Use it from <see cref="Initialize"/> or later.
    /// </summary>
    /// <remarks>
    /// The actions are the values of the enum marked <see cref="InputActionsAttribute"/>. For a game played together,
    /// read each player's own with <see cref="Players"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The actions are not ready yet: the game is still being created.</exception>
    public InputActions Actions
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// Gets the assets of the game, to load its files, such as <c>Assets.Load(Assets.Sprites.Duck)</c>. Use it from
    /// <see cref="Initialize"/> or later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The assets are not ready yet: the game is still being created.</exception>
    public AssetLibrary Assets
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// Gets or sets the color behind everything your game draws. Khaos fills the game with it before each
    /// <see cref="Draw"/>. The default is black.
    /// </summary>
    /// <remarks>
    /// The bars around the game keep the color of <see cref="GraphicsOptions.LetterboxColor"/>.
    /// </remarks>
    public Color Background { get; protected set; } = Color.Black;

    /// <summary>
    /// Gets the rectangle of the whole game, from (0, 0) to the size its constructor gives, in units. It stays the same
    /// when the window changes size.
    /// </summary>
    public Rect Bounds => new(0f, 0f, Size.Width, Size.Height);

    /// <summary>
    /// Gets the clock of the game, to slow it down or freeze it. Use it from <see cref="Initialize"/> or later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The clock is not ready yet: the game is still being created.</exception>
    public GameClock Clock
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// Gets the seats of the gamepads, to read their buttons and their sticks. Use it from <see cref="Initialize"/> or
    /// later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The gamepads are not ready yet: the game is still being created.</exception>
    public GamepadSeats Gamepads
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// Gets the keyboard of the player, to read its keys. Use it from <see cref="Initialize"/> or later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The keyboard is not ready yet: the game is still being created.</exception>
    public Keyboard Keyboard
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// Gets the mouse of the player, to read its position and its buttons. Use it from <see cref="Initialize"/> or later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The mouse is not ready yet: the game is still being created.</exception>
    public Mouse Mouse
    {
        get => field ?? throw NotReady();
        private set;
    }

    /// <summary>
    /// Gets the input of each player of a game played together, one per seat of gamepad, whether someone plays or not. Use
    /// it from <see cref="Initialize"/> or later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The players are not ready yet: the game is still being created.</exception>
    public ReadOnlySpan<PlayerInput> Players => _input is null ? throw NotReady() : _input.Players;

    /// <summary>
    /// Gets the window the game runs in. Use it from <see cref="Initialize"/> or later.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet: the game is still being created.</exception>
    public Window Window
    {
        get => field ?? throw NotReady();
        private set;
    }

    internal bool ExitRequested { get; private set; }

    internal SizeI Size { get; }

    /// <summary>
    /// Closes the game once the current frame ends.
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
    /// Draws the frame. Khaos calls it once per frame, last, and shows what you drew when it returns.
    /// </summary>
    /// <param name="canvas">The canvas to draw the frame on.</param>
    /// <param name="frame">The frame, with its time and how far it is between two fixed steps.</param>
    protected internal abstract void Draw(Canvas canvas, Frame frame);

    /// <summary>
    /// Moves the game forward by one fixed step. Khaos calls it at a steady rate, 60 times per second by default, so
    /// zero, one or several times per frame.
    /// </summary>
    /// <param name="time">The fixed clock, whose <see cref="GameTime.Delta"/> never changes.</param>
    protected internal virtual void FixedUpdate(GameTime time)
    {
    }

    /// <summary>
    /// Prepares the game. Khaos calls it once, after the window opens and before the first frame.
    /// </summary>
    protected internal virtual void Initialize()
    {
    }

    /// <summary>
    /// Reacts to something that happened, such as a key pressed. Khaos calls it once per event, before the frame
    /// draws.
    /// </summary>
    /// <param name="e">The event. Match it with a <see langword="switch"/> or <see langword="is"/>.</param>
    protected internal virtual void OnEvent(Event e)
    {
    }

    /// <summary>
    /// Reacts to the player asking to close the game, after <see cref="OnEvent"/> receives <see cref="QuitRequested"/>.
    /// By default it calls <see cref="Exit"/>.
    /// </summary>
    /// <remarks>
    /// Override it to ask the player first, such as "Save before quitting?", and call <see cref="Exit"/> once they
    /// confirm.
    /// </remarks>
    protected internal virtual void OnQuitRequested() => Exit();

    /// <summary>
    /// Ends the game. Khaos calls it once, after the last frame and before the window closes, when
    /// <see cref="Initialize"/> has run.
    /// </summary>
    protected internal virtual void Shutdown()
    {
    }

    /// <summary>
    /// Updates what follows the frames, such as an animation. Khaos calls it once per frame, after the fixed steps.
    /// </summary>
    /// <param name="time">The frame clock, with the time since the last frame.</param>
    protected internal virtual void Update(GameTime time)
    {
    }

    private static InvalidOperationException NotReady([CallerMemberName] string name = "")
        => new($"The game is still being created, so {name} is not ready yet. Use it from Initialize or later.");
}
