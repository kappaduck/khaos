// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using System.Buffers;
using System.Text;

namespace KappaDuck.Khaos.Windowing;

/// <summary>
/// The window of your game, with its title, its size and its place on the screen.
/// </summary>
/// <remarks>
/// Sizes and places are in logical units, which follow the scale of the screen, so a window looks as large on a sharp
/// screen as on any other. The system can apply a change a moment later, or adjust it.
/// </remarks>
public sealed class Window
{
    private const int MaxTitleBytes = 256;
    private const int NoNativeLimit = short.MaxValue;

    private bool _canMove;
    private bool _opened;
    private SDL_Window* _handle;
    private SizeI _maximumSize;
    private SizeI _minimumSize;

    internal Window()
    {
    }

    /// <summary>
    /// Whether the window has no title bar and no borders.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Borderless
    {
        get => Has(SDL_WindowFlags.Borderless);
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowBordered(Handle, !value)));
    }

    /// <summary>
    /// Whether the game can move the window.
    /// </summary>
    /// <remarks>
    /// It cannot on Linux with Wayland, nor in the browser, where the system places the window.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    public bool CanMove
    {
        get
        {
            ThrowIfNotOpen();
            return _canMove;
        }
    }

    /// <summary>
    /// The screen that the window is on. Set it to move the window to the middle of another screen.
    /// </summary>
    /// <remarks>
    /// Use <see cref="Restore"/> first when the window is maximized. It does nothing when <see cref="CanMove"/> is
    /// <see langword="false"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The screen could not be read, or the operating system refused the change.</exception>
    public Display Display
    {
        get => new(SDL3.ThrowIfZero(unsafe (SDL3.GetDisplayForWindow(Handle))));
        set => SDL3.ThrowIfFailed(TryMoveKeepingSize(value, null, null) || !CanMove);
    }

    /// <summary>
    /// Whether the window can have the focus. Without it, the window receives no keys. <see langword="true"/> by
    /// default.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Focusable
    {
        get => !Has(SDL_WindowFlags.NotFocusable);
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowFocusable(Handle, value)));
    }

    /// <summary>
    /// Whether the window has the focus, so the player is using it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    public bool Focused => Has(SDL_WindowFlags.InputFocus);

    /// <summary>
    /// Whether the window covers the whole screen. The screen keeps its resolution.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Fullscreen
    {
        get => Has(SDL_WindowFlags.Fullscreen);
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowFullscreen(Handle, value)));
    }

    /// <summary>
    /// Whether the window is hidden, even from the taskbar.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    public bool Hidden => Has(SDL_WindowFlags.Hidden);

    /// <summary>
    /// Whether the window is maximized.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    public bool Maximized => Has(SDL_WindowFlags.Maximized);

    /// <summary>
    /// The largest size that the player can give the window, in logical units.
    /// </summary>
    /// <remarks>
    /// A side of 0 has no limit, which is the default. In the browser, setting it does nothing, since the page gives
    /// the window its size.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The width or the height is negative, or smaller than the one of <see cref="MinimumSize"/>.</exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public SizeI MaximumSize
    {
        get
        {
            ThrowIfNotOpen();
            return _maximumSize;
        }
        set
        {
            ThrowIfNegative(value);
            ThrowIfNotOpen();

            if (Crosses(value, _minimumSize))
                throw new ArgumentOutOfRangeException(nameof(value), value, "The maximum size must not be smaller than the minimum size.");

            if (OperatingSystem.IsBrowser())
                return;

            ApplyLimits(value, _minimumSize);
            _maximumSize = value;
        }
    }

    /// <summary>
    /// Whether the window is minimized.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    public bool Minimized => Has(SDL_WindowFlags.Minimized);

    /// <summary>
    /// The smallest size that the player can give the window, in logical units.
    /// </summary>
    /// <remarks>
    /// A side of 0 has no limit, which is the default. In the browser, setting it does nothing, since the page gives
    /// the window its size.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The width or the height is negative, or larger than the one of <see cref="MaximumSize"/>.</exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public SizeI MinimumSize
    {
        get
        {
            ThrowIfNotOpen();
            return _minimumSize;
        }
        set
        {
            ThrowIfNegative(value);
            ThrowIfNotOpen();

            if (Crosses(_maximumSize, value))
                throw new ArgumentOutOfRangeException(nameof(value), value, "The minimum size must not be larger than the maximum size.");

            if (OperatingSystem.IsBrowser())
                return;

            ApplyLimits(_maximumSize, value);
            _minimumSize = value;
        }
    }

    /// <summary>
    /// Whether the player cannot see the window at all, such as when another one covers it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    public bool Occluded => Has(SDL_WindowFlags.Occluded);

    /// <summary>
    /// How opaque the window is, from 0, which is invisible, to 1, the default.
    /// </summary>
    /// <remarks>
    /// In the browser, the window is always opaque.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is below 0, above 1 or not a number.</exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public float Opacity
    {
        get => SDL3.ThrowIfNegative(unsafe (SDL3.GetWindowOpacity(Handle)));
        set
        {
            if (float.IsNaN(value))
                throw new ArgumentOutOfRangeException(nameof(value), value, "The opacity must be a number.");

            ArgumentOutOfRangeException.ThrowIfNegative(value);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1f);

            ThrowIfNotOpen();

            if (OperatingSystem.IsBrowser())
                return;

            SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowOpacity(Handle, value)));
        }
    }

    /// <summary>
    /// How many real pixels one logical unit takes, such as 1 at 100 % or 2 at 200 %.
    /// </summary>
    /// <remarks>
    /// It changes when the window goes to another screen, or when the player changes the scale of the screen.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The density could not be read.</exception>
    public float PixelDensity => SDL3.ThrowIfZero(unsafe (SDL3.GetWindowDisplayScale(Handle)));

    /// <summary>
    /// Where the window is on its <see cref="Display"/>, in logical units from the top-left corner of the screen.
    /// </summary>
    /// <remarks>
    /// Use <see cref="Restore"/> first when the window is maximized. It does nothing when <see cref="CanMove"/> is
    /// <see langword="false"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The position could not be read, or the operating system refused the change.</exception>
    public PointI Position
    {
        get
        {
            Display display = Display;

            SDL3.ThrowIfFailed(unsafe (SDL3.GetWindowPosition(Handle, out int x, out int y)));

            RectI bounds = display.NativeBounds();
            return WindowScale.ToLogical(new PointI(x - bounds.X, y - bounds.Y), display.ContentScale());
        }
        set => MoveTo(Display, value);
    }

    /// <summary>
    /// Whether the player can resize the window by its edges.
    /// </summary>
    /// <remarks>
    /// In the browser, it is always <see langword="true"/>, since the page gives the window its size.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Resizable
    {
        get => Has(SDL_WindowFlags.Resizable);
        set
        {
            ThrowIfNotOpen();

            if (OperatingSystem.IsBrowser())
                return;

            SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowResizable(Handle, value)));
        }
    }

    /// <summary>
    /// The size of the window in logical units, without its borders and its title bar.
    /// </summary>
    /// <remarks>
    /// The system can make it smaller, such as to fit the screen. In the browser, setting it does nothing, since the
    /// page gives the window its size.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The width or the height is 0 or negative.</exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public SizeI Size
    {
        get
        {
            (SizeI native, float contentScale) = GetNativeSize();
            return WindowScale.ToLogical(native, contentScale);
        }
        set
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value.Width);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value.Height);

            ThrowIfNotOpen();

            if (OperatingSystem.IsBrowser())
                return;

            SizeI native = WindowScale.ToNative(value, ContentScale);

            SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowSize(Handle, native.Width, native.Height)));
        }
    }

    /// <summary>
    /// The size of the window in real pixels. On a screen at 200 %, it is twice as large as <see cref="Size"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The size could not be read.</exception>
    public SizeI SizeInPixels
    {
        get
        {
            SDL3.ThrowIfFailed(unsafe (SDL3.GetWindowSizeInPixels(Handle, out int width, out int height)));
            return new SizeI(width, height);
        }
    }

    /// <summary>
    /// The title of the window.
    /// </summary>
    /// <remarks>
    /// For a title that changes all the time, such as one with the frames per second, use
    /// <see cref="SetTitle(ref DefaultInterpolatedStringHandler)"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public string Title
    {
        get => unsafe (SDL3.GetWindowTitle(Handle)) ?? string.Empty;
        set => SetTitle(value);
    }

    internal float ContentScale => GetNativeSize().ContentScale;

    internal SDL_Window* Handle
    {
        get
        {
            GameThread.ThrowIfNotCurrent();

            ThrowIfNotOpen();
            return _handle;
        }
    }

    internal bool HiddenByGame { get; private set; }

    /// <summary>
    /// Hides the window, even from the taskbar. The game keeps running.
    /// </summary>
    /// <remarks>
    /// Only <see cref="Show"/> brings it back, since the player cannot. In the browser, it does nothing.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Hide()
    {
        ThrowIfNotOpen();

        if (OperatingSystem.IsBrowser())
            return;

        SDL3.ThrowIfFailed(unsafe (SDL3.HideWindow(Handle)));
        HiddenByGame = true;
    }

    /// <summary>
    /// Makes the window as large as the screen allows, with its title bar.
    /// </summary>
    /// <remarks>
    /// It works only when the window is <see cref="Resizable"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Maximize() => SDL3.ThrowIfFailed(unsafe (SDL3.MaximizeWindow(Handle)));

    /// <summary>
    /// Minimizes the window to the taskbar.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Minimize() => SDL3.ThrowIfFailed(unsafe (SDL3.MinimizeWindow(Handle)));

    /// <summary>
    /// Moves the window to a place on a screen.
    /// </summary>
    /// <remarks>
    /// Use <see cref="Restore"/> first when the window is maximized. It does nothing when <see cref="CanMove"/> is
    /// <see langword="false"/>.
    /// </remarks>
    /// <param name="display">The screen to move the window to.</param>
    /// <param name="position">Where to put the window, in logical units from the top-left corner of the screen.</param>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The screen could not be read, or the operating system refused the change.</exception>
    public void MoveTo(Display display, PointI position)
        => SDL3.ThrowIfFailed(TryMoveKeepingSize(display, position.X, position.Y) || !CanMove);

    /// <summary>
    /// Gives a maximized or minimized window the size and the place that it had before.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Restore() => SDL3.ThrowIfFailed(unsafe (SDL3.RestoreWindow(Handle)));

    /// <summary>
    /// Changes the title of the window, from a text with values in it, such as <c>$"Score {score}"</c>.
    /// </summary>
    /// <remarks>
    /// Use it for a title that changes all the time. Otherwise, set <see cref="Title"/>.
    /// </remarks>
    /// <param name="title">The new title.</param>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void SetTitle(ref DefaultInterpolatedStringHandler title)
    {
        try
        {
            SetTitle(title.Text);
        }
        finally
        {
            title.Clear();
        }
    }

    /// <summary>
    /// Changes the title of the window, from characters that you already have.
    /// </summary>
    /// <param name="title">The new title.</param>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void SetTitle(ReadOnlySpan<char> title)
    {
        int maxBytes = Encoding.UTF8.GetMaxByteCount(title.Length) + 1;
        byte[]? rented = maxBytes > MaxTitleBytes ? ArrayPool<byte>.Shared.Rent(maxBytes) : null;

        Span<byte> bytes = rented ?? stackalloc byte[MaxTitleBytes];

        try
        {
            int written = Encoding.UTF8.GetBytes(title, bytes);
            bytes[written] = 0;

            SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowTitle(Handle, in bytes[0])));
        }
        finally
        {
            if (rented is not null)
                ArrayPool<byte>.Shared.Return(rented);
        }
    }

    /// <summary>
    /// Shows a window that <see cref="Hide"/> has hidden. In the browser, it does nothing.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Show()
    {
        ThrowIfNotOpen();

        if (OperatingSystem.IsBrowser())
            return;

        SDL3.ThrowIfFailed(unsafe (SDL3.ShowWindow(Handle)));
        HiddenByGame = false;
    }

    /// <summary>
    /// Describes the window for the logs, such as <c>Window "Ball" 1280 × 720</c>.
    /// </summary>
    /// <returns>The title and the size, or whether the window is closed or not open yet.</returns>
    public override string ToString()
    {
        if (_handle is null)
            return _opened ? "Window, closed" : "Window, not open yet";

        if (!GameThread.IsCurrent)
            return "Window, open";

        SizeI size = Size;
        return $"Window \"{Title}\" {size.Width} × {size.Height}";
    }

    internal void Close()
    {
        if (_handle is null)
            return;

        unsafe
        {
            SDL3.DestroyWindow(_handle);
        }

        _handle = null;
    }

    internal void Open(string? gameName, WindowOptions options)
    {
        if (_opened)
            throw new InvalidOperationException("The window has already been opened. A window opens only once.");

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(options.Height);

        if (SDL3.WasInit(SDL_InitFlags.Video) == SDL_InitFlags.None)
            throw new InvalidOperationException("The engine is not started. Start it before opening a window.");

        Display display = options.Display is { } key && Display.Find(key) is { } chosen ? chosen : Display.Primary;
        string title = options.Title is { Length: > 0 } given ? given : gameName ?? string.Empty;

        _handle = Create(title, display, options);
        _canMove = SDL3.GetCurrentVideoDriver() is "windows" or "x11";
        _opened = true;

        try
        {
            ApplyLogicalSize(new SizeI(options.Width, options.Height));
            _ = TryMoveKeepingSize(display, options.Position?.X, options.Position?.Y);

            Show();
        }
        catch
        {
            Close();
            throw;
        }

        void ApplyLogicalSize(SizeI logical)
        {
            if (WindowScale.ToNative(logical, ContentScale) != logical)
                Size = logical;
        }
    }

    internal void ReapplyLimits()
    {
        if (_maximumSize != default || _minimumSize != default)
            ApplyLimits(_maximumSize, _minimumSize);
    }

    internal void ThrowIfNotOpen()
    {
        if (_handle is not null)
            return;

        throw new InvalidOperationException(_opened
            ? "The window is closed: the game has exited."
            : "The window is not open yet. Use it from Initialize or later.");
    }

    private static SDL_Window* Create(string title, Display display, WindowOptions options)
    {
        uint properties = SDL3.ThrowIfZero(SDL3.CreateProperties());
        int centered = CenteredOn(display.Id);

        try
        {
            SDL3.ThrowIfFailed(SDL3.SetStringProperty(properties, SDL3.WindowCreateTitle, title));
            SDL3.ThrowIfFailed(SDL3.SetNumberProperty(properties, SDL3.WindowCreateWidth, options.Width));
            SDL3.ThrowIfFailed(SDL3.SetNumberProperty(properties, SDL3.WindowCreateHeight, options.Height));
            SDL3.ThrowIfFailed(SDL3.SetNumberProperty(properties, SDL3.WindowCreateFlags, ToState(options)));
            SDL3.ThrowIfFailed(SDL3.SetNumberProperty(properties, SDL3.WindowCreateX, centered));
            SDL3.ThrowIfFailed(SDL3.SetNumberProperty(properties, SDL3.WindowCreateY, centered));

            return SDL3.ThrowIfNull(SDL3.CreateWindowWithProperties(properties));
        }
        finally
        {
            SDL3.DestroyProperties(properties);
        }

        static long ToState(WindowOptions options)
        {
            SDL_WindowFlags states = SDL_WindowFlags.HighPixelDensity;

            states |= OperatingSystem.IsBrowser()
                ? SDL_WindowFlags.OpenGL | SDL_WindowFlags.Resizable
                : SDL_WindowFlags.Hidden;

            if (options.Fullscreen)
                states |= SDL_WindowFlags.Fullscreen;

            if (options.Resizable)
                states |= SDL_WindowFlags.Resizable;

            if (options.Borderless)
                states |= SDL_WindowFlags.Borderless;

            return (long)states;
        }
    }

    private bool Has(SDL_WindowFlags state) => (unsafe (SDL3.GetWindowFlags(Handle)) & state) == state;

    private bool TryMoveKeepingSize(Display display, int? x, int? y)
    {
        Display target = display.Connected ? display : Display.Primary;
        SizeI logical = Size;

        if (!TrySetNativePosition(target, x, y))
            return false;

        if (Size == logical)
            return true;

        ReapplyLimits();

        Size = logical;
        return TrySetNativePosition(target, x, y);
    }

    private bool TrySetNativePosition(Display display, int? x, int? y)
    {
        SDL_Window* window = Handle;

        int centered = CenteredOn(display.Id);

        RectI bounds = display.NativeBounds();
        PointI offset = WindowScale.ToNative(new PointI(x ?? 0, y ?? 0), display.ContentScale());

        int nativeX = x is null ? centered : bounds.X + offset.X;
        int nativeY = y is null ? centered : bounds.Y + offset.Y;

        return unsafe (SDL3.SetWindowPosition(window, nativeX, nativeY));
    }

    private void ApplyLimits(SizeI maximum, SizeI minimum)
    {
        float contentScale = ContentScale;

        SizeI nativeMaximum = ToNativeMaximum(maximum, contentScale);
        SizeI nativeMinimum = WindowScale.ToNative(minimum, contentScale);

        SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowMaximumSize(Handle, 0, 0)));
        SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowMinimumSize(Handle, nativeMinimum.Width, nativeMinimum.Height)));
        SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowMaximumSize(Handle, nativeMaximum.Width, nativeMaximum.Height)));

        static SizeI ToNativeMaximum(SizeI maximum, float contentScale)
        {
            if (maximum == default)
                return maximum;

            SizeI native = WindowScale.ToNative(maximum, contentScale);

            return new SizeI(
                maximum.Width == 0 ? NoNativeLimit : native.Width,
                maximum.Height == 0 ? NoNativeLimit : native.Height);
        }
    }

    private static int CenteredOn(uint display) => (int)(SDL3.WindowposCenteredMask | display);

    private static bool Crosses(SizeI maximum, SizeI minimum)
        => (maximum.Width > 0 && maximum.Width < minimum.Width) || (maximum.Height > 0 && maximum.Height < minimum.Height);

    private (SizeI Native, float ContentScale) GetNativeSize()
    {
        SDL3.ThrowIfFailed(unsafe (SDL3.GetWindowSize(Handle, out int width, out int height)));

        float contentScale = WindowScale.ContentScale(PixelDensity, width, SizeInPixels.Width);
        return (new SizeI(width, height), contentScale);
    }

    private static void ThrowIfNegative(SizeI value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value.Width);
        ArgumentOutOfRangeException.ThrowIfNegative(value.Height);
    }
}
