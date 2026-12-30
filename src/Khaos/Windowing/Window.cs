// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using System.Buffers;
using System.Text;

namespace KappaDuck.Khaos.Windowing;

/// <summary>
/// The window your game runs in, with its title, its size, and whether it is fullscreen.
/// </summary>
/// <remarks>
/// Sizes and positions are in logical units. The operating system applies some changes, such as a new size or
/// fullscreen, a moment later, and may adjust them.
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
    /// Gets or sets a value indicating whether the window has no title bar and no borders.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Borderless
    {
        get => Has(SDL_WindowFlags.Borderless);
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowBordered(Handle, !value)));
    }

    /// <summary>
    /// Gets a value indicating whether the game can move the window with <see cref="Position"/>, <see cref="MoveTo"/>
    /// and <see cref="Display"/>.
    /// </summary>
    /// <remarks>
    /// <see langword="false"/> on Linux with Wayland and in the browser, where the system places the window itself.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    public bool CanMove
    {
        get
        {
            ThrowIfNotOpen();
            return _canMove;
        }
    }

    /// <summary>
    /// Gets or sets the screen the window is on.
    /// </summary>
    /// <remarks>
    /// Setting a screen centers the window on it. To move a maximized window, use <see cref="Restore"/> first. Where
    /// <see cref="CanMove"/> is <see langword="false"/>, it does nothing.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The screen could not be read, or the operating system refused the change.</exception>
    public Display Display
    {
        get => new(SDL3.ThrowIfZero(unsafe (SDL3.GetDisplayForWindow(Handle))));
        set => SDL3.ThrowIfFailed(TryMoveKeepingSize(value, null, null) || !CanMove);
    }

    /// <summary>
    /// Gets or sets a value indicating whether the window can take the keyboard focus.
    /// </summary>
    /// <remarks>
    /// <see langword="true"/> by default. A window that cannot take the focus receives no keys.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Focusable
    {
        get => !Has(SDL_WindowFlags.NotFocusable);
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowFocusable(Handle, value)));
    }

    /// <summary>
    /// Gets a value indicating whether the window has the keyboard focus, which means the player is using it.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    public bool Focused => Has(SDL_WindowFlags.InputFocus);

    /// <summary>
    /// Gets or sets a value indicating whether the window covers the whole screen.
    /// </summary>
    /// <remarks>
    /// The window covers the screen it is on, and the screen keeps its resolution.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public bool Fullscreen
    {
        get => Has(SDL_WindowFlags.Fullscreen);
        set => SDL3.ThrowIfFailed(unsafe (SDL3.SetWindowFullscreen(Handle, value)));
    }

    /// <summary>
    /// Gets a value indicating whether the window is hidden, with no trace on the desktop or in the taskbar.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    public bool Hidden => Has(SDL_WindowFlags.Hidden);

    /// <summary>
    /// Gets a value indicating whether the window is maximized.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    public bool Maximized => Has(SDL_WindowFlags.Maximized);

    /// <summary>
    /// Gets or sets the largest size the player can give the window, in logical units.
    /// </summary>
    /// <remarks>
    /// A width or a height of 0, the default, means no limit on that side. In the browser, the page gives the window
    /// its size, so setting it does nothing.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The width or the height is negative, or smaller than <see cref="MinimumSize"/> on a side both limit.
    /// </exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Gets a value indicating whether the window is minimized to the taskbar.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    public bool Minimized => Has(SDL_WindowFlags.Minimized);

    /// <summary>
    /// Gets or sets the smallest size the player can give the window, in logical units.
    /// </summary>
    /// <remarks>
    /// A width or a height of 0, the default, means no limit on that side. In the browser, the page gives the window
    /// its size, so setting it does nothing.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The width or the height is negative, or larger than <see cref="MaximumSize"/> on a side both limit.
    /// </exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Gets a value indicating whether the window is completely covered by other windows, or not visible at all.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    public bool Occluded => Has(SDL_WindowFlags.Occluded);

    /// <summary>
    /// Gets or sets how opaque the whole window is, from 0 (invisible) to 1 (fully opaque, the default).
    /// </summary>
    /// <remarks>
    /// In the browser, the window always stays opaque.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The value is below 0, above 1 or not a number.</exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Gets how many real pixels the screen has for each logical unit of the window, such as 1 at 100 % or 2 at 200 %.
    /// </summary>
    /// <remarks>
    /// It changes when the player moves the window to another screen or changes the scale setting of their screen.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The density could not be read.</exception>
    public float PixelDensity => SDL3.ThrowIfZero(unsafe (SDL3.GetWindowDisplayScale(Handle)));

    /// <summary>
    /// Gets or sets where the window is on its screen, in logical units from the top-left corner of
    /// <see cref="Display"/>.
    /// </summary>
    /// <remarks>
    /// To move a maximized window, use <see cref="Restore"/> first. Where <see cref="CanMove"/> is
    /// <see langword="false"/>, setting it does nothing.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Gets or sets a value indicating whether the player can resize the window by dragging its edges.
    /// </summary>
    /// <remarks>
    /// In the browser, the page gives the window its size, so it is always <see langword="true"/> and setting it does
    /// nothing.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Gets or sets the size of the inside of the window, without its borders and title bar, in logical units.
    /// </summary>
    /// <remarks>
    /// The operating system can keep the window smaller than asked, for example to fit it on the screen. In the
    /// browser, the page gives the window its size, so setting it does nothing.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">The width or the height is 0 or negative.</exception>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Gets the size of the inside of the window in real pixels on the screen.
    /// </summary>
    /// <remarks>
    /// Equal to <see cref="Size"/> on a screen at 100 %; twice as large on a screen at 200 %.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Gets or sets the text in the title bar of the window.
    /// </summary>
    /// <remarks>
    /// For a title that changes all the time, such as a frame counter, use
    /// <see cref="SetTitle(ref DefaultInterpolatedStringHandler)"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Hides the window from the desktop and the taskbar. The game keeps running.
    /// </summary>
    /// <remarks>
    /// The player cannot bring a hidden window back, so show it again with <see cref="Show"/>. In the browser, the
    /// page shows the game, so it does nothing.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Makes the window as large as the screen allows, keeping its title bar and borders.
    /// </summary>
    /// <remarks>
    /// Only a window the player can resize can be maximized; see <see cref="Resizable"/>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Maximize() => SDL3.ThrowIfFailed(unsafe (SDL3.MaximizeWindow(Handle)));

    /// <summary>
    /// Minimizes the window to the taskbar.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Minimize() => SDL3.ThrowIfFailed(unsafe (SDL3.MinimizeWindow(Handle)));

    /// <summary>
    /// Moves the window to a screen, at a position on that screen in logical units.
    /// </summary>
    /// <remarks>
    /// The same as setting <see cref="Display"/> then <see cref="Position"/>, in one move. To move a maximized window,
    /// use <see cref="Restore"/> first. Where <see cref="CanMove"/> is <see langword="false"/>, it does nothing.
    /// </remarks>
    /// <param name="display">The screen to move the window to.</param>
    /// <param name="position">The distance from the top-left corner of that screen to the top-left corner of the window.</param>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The screen could not be read, or the operating system refused the change.</exception>
    public void MoveTo(Display display, PointI position)
        => SDL3.ThrowIfFailed(TryMoveKeepingSize(display, position.X, position.Y) || !CanMove);

    /// <summary>
    /// Brings a maximized or minimized window back to its size and place before.
    /// </summary>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
    /// <exception cref="PlatformException">The operating system refused the change.</exception>
    public void Restore() => SDL3.ThrowIfFailed(unsafe (SDL3.RestoreWindow(Handle)));

    /// <summary>
    /// Changes the text in the title bar of the window, from an interpolated string.
    /// </summary>
    /// <remarks>
    /// Use it for a title that changes all the time, such as a frame counter. For a title that rarely changes, setting
    /// <see cref="Title"/> is just as good.
    /// </remarks>
    /// <param name="title">The new title, as an interpolated string.</param>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Changes the text in the title bar of the window, from characters you already have.
    /// </summary>
    /// <remarks>
    /// For text you already hold, such as the name a player is typing.
    /// </remarks>
    /// <param name="title">The new title.</param>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Shows a window hidden with <see cref="Hide"/>.
    /// </summary>
    /// <remarks>
    /// In the browser, the page shows the game, so it does nothing.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The window is not open yet, or the game has exited and closed it.</exception>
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
    /// Describes the window for the debugger and the logs, such as <c>Window "Ball" 1280 × 720</c>.
    /// </summary>
    /// <returns>The title and the size, or whether the window is not open yet or closed.</returns>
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
