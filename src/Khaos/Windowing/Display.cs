// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Interop.SDL.Marshalling;
using KappaDuck.Khaos.Mathematics;
using System.Collections.Concurrent;
using System.Numerics;

namespace KappaDuck.Khaos.Windowing;

/// <summary>
/// A screen of the computer.
/// </summary>
/// <remarks>
/// A screen that is unplugged then plugged back is a new <see cref="Display"/>. In the browser, the game always has a
/// single screen.
/// </remarks>
public readonly struct Display : IEqualityOperators<Display, Display, bool>, IEquatable<Display>
{
    private const int MaxScreens = 16;

    private static readonly ConcurrentDictionary<uint, string> _names = [];

    internal Display(uint id) => Id = id;

    /// <summary>
    /// The main screen, the one that the player chose in the settings of the computer.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">No screen is connected.</exception>
    public static Display Primary
    {
        get
        {
            ThrowIfUnreadable();
            return new(SDL3.ThrowIfZero(SDL3.GetPrimaryDisplay()));
        }
    }

    /// <summary>
    /// Whether the screen is still connected.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    public bool Connected
    {
        get
        {
            ThrowIfUnreadable();
            return SDL3.GetDisplayName(Id) is not null;
        }
    }

    /// <summary>
    /// A name that only this screen has, the same from one run to the next. Save it to open the game on the same
    /// screen.
    /// </summary>
    /// <remarks>
    /// It is the <see cref="Name"/>. When two screens share it, the second one from the left is <c>U28E590 #2</c>.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public string Key
    {
        get
        {
            string name = Name;
            RectI bounds = NativeBounds();

            using OwnedBuffer<uint> screens = GetScreens();

            int length = screens.Length;

            Span<RectI> others = length <= MaxScreens ? stackalloc RectI[MaxScreens] : new RectI[length];
            int count = 0;

            foreach (uint id in screens)
            {
                if (id == Id)
                    continue;

                Display display = new(id);

                if (display.Name == name)
                    others[count++] = display.NativeBounds();
            }

            return DisplayKey.Of(name, DisplayKey.Rank(bounds, others[..count]));
        }
    }

    /// <summary>
    /// The name of the screen, such as <c>U28E590</c>.
    /// </summary>
    /// <remarks>
    /// Two screens of the same model have the same name. Use <see cref="Key"/> to tell them apart.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public string Name
    {
        get
        {
            ThrowIfUnreadable();

            byte* name = SDL3.ThrowIfNull(SDL3.GetDisplayName(Id));
            return _names.TryGetValue(Id, out string? known) ? known : unsafe (Remember(Id, name));
        }
    }

    /// <summary>
    /// How many real pixels one logical unit takes, such as 1 at 100 % or 1.5 at 150 %.
    /// </summary>
    /// <remarks>
    /// It is the scale that the player chose for the screen.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public float PixelDensity => CurrentMode().PixelDensity * ContentScale();

    /// <summary>
    /// How many times per second the screen refreshes, such as 60 or 144. It is 0 when the system does not say.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public float RefreshRate => CurrentMode().RefreshRate;

    /// <summary>
    /// The size of the whole screen, in logical units like the size of a window.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public SizeI Size => WindowScale.ToLogical(NativeBounds().Size, ContentScale());

    /// <summary>
    /// The resolution of the screen in real pixels, such as 2560 × 1440.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public SizeI SizeInPixels => WindowScale.ToPixels(NativeBounds().Size, CurrentMode().PixelDensity);

    /// <summary>
    /// The part of the screen that the taskbar leaves free, in logical units from the top-left corner of the screen.
    /// </summary>
    /// <remarks>
    /// It is the whole screen when the system does not say.
    /// </remarks>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public RectI UsableArea => WindowScale.ToLogical(NativeUsableArea(), ContentScale());

    /// <summary>
    /// The part of the screen that the taskbar leaves free, in real pixels from the top-left corner of the screen.
    /// </summary>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    /// <exception cref="PlatformException">The screen is no longer connected.</exception>
    public RectI UsableAreaInPixels => WindowScale.ToPixels(NativeUsableArea(), CurrentMode().PixelDensity);

    internal uint Id { get; }

    /// <summary>
    /// Checks whether two values are the same screen.
    /// </summary>
    /// <param name="left">The first screen.</param>
    /// <param name="right">The second screen.</param>
    /// <returns><see langword="true"/> when they are the same screen.</returns>
    public static bool operator ==(Display left, Display right) => left.Equals(right);

    /// <summary>
    /// Checks whether two values are different screens.
    /// </summary>
    /// <param name="left">The first screen.</param>
    /// <param name="right">The second screen.</param>
    /// <returns><see langword="true"/> when they are different screens.</returns>
    public static bool operator !=(Display left, Display right) => !left.Equals(right);

    /// <summary>
    /// Finds a screen by its <see cref="Key"/> or its <see cref="Name"/>.
    /// </summary>
    /// <remarks>
    /// Upper and lower case count. When several screens share the name, it gives the one on the left.
    /// </remarks>
    /// <param name="key">The key or the name to look for.</param>
    /// <returns>The screen, or <see langword="null"/> when no connected screen has it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    public static Display? Find(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        (string name, int rank) = DisplayKey.Parse(key);
        return FromLeft(name, rank) ?? (rank > 1 ? FromLeft(key, 1) : null);
    }

    /// <summary>
    /// Lists the screens that are connected now.
    /// </summary>
    /// <returns>The screens, in a new list each time.</returns>
    /// <exception cref="InvalidOperationException">The game is not running. Use the screens from <c>Initialize</c> until it exits.</exception>
    public static IReadOnlyList<Display> GetAll()
    {
        using OwnedBuffer<uint> screens = GetScreens();

        Display[] displays = new Display[screens.Length];

        for (int i = 0; i < screens.Length; i++)
            displays[i] = new Display(screens[i]);

        return displays;
    }

    /// <inheritdoc/>
    public bool Equals(Display other) => Id == other.Id;

    /// <inheritdoc/>
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Display other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => Id.GetHashCode();

    /// <summary>
    /// Gives the name of the screen, for the logs.
    /// </summary>
    /// <returns>The name, or <c>Display</c> and a number once the screen is gone.</returns>
    public override string ToString()
    {
        if (GameThread.IsCurrent && SDL3.GetDisplayName(Id) is not null)
            return Name;

        return _names.TryGetValue(Id, out string? known) ? known : $"Display {Id}";
    }

    internal static bool Forget(Display display) => _names.TryRemove(display.Id, out _);

    internal static void ForgetAll() => _names.Clear();

    internal float ContentScale()
    {
        ThrowIfUnreadable();
        return SDL3.ThrowIfZero(SDL3.GetDisplayContentScale(Id));
    }

    internal RectI NativeBounds()
    {
        ThrowIfUnreadable();
        SDL3.ThrowIfFailed(SDL3.GetDisplayBounds(Id, out RectI bounds));
        return bounds;
    }

    private SDL_DisplayMode CurrentMode()
    {
        ThrowIfUnreadable();

        SDL_DisplayMode* mode = SDL3.ThrowIfNull(SDL3.GetCurrentDisplayMode(Id));

        return unsafe (*mode);
    }

    private RectI NativeUsableArea()
    {
        ThrowIfUnreadable();
        SDL3.ThrowIfFailed(SDL3.GetDisplayUsableBounds(Id, out RectI usable));
        RectI bounds = NativeBounds();

        return new RectI(usable.X - bounds.X, usable.Y - bounds.Y, usable.Width, usable.Height);
    }

    private static Display? FromLeft(string name, int rank)
    {
        using OwnedBuffer<uint> screens = GetScreens();

        int length = screens.Length;

        Span<uint> matches = length <= MaxScreens ? stackalloc uint[MaxScreens] : new uint[length];
        Span<RectI> bounds = length <= MaxScreens ? stackalloc RectI[MaxScreens] : new RectI[length];

        int count = WithName(name, screens.Span, matches, bounds);
        int index = DisplayKey.Pick(rank, bounds[..count]);

        return index < 0 ? null : new Display(matches[index]);
    }

    private static OwnedBuffer<uint> GetScreens()
    {
        ThrowIfUnreadable();
        return SDL3.GetDisplays(out _);
    }

    /// <safety>
    /// <paramref name="bytes"/> must be a null-terminated UTF-8 string that stays valid until this returns.
    /// </safety>
    private static unsafe string Remember(uint id, byte* bytes)
    {
        string name = unsafe (Utf8StringMarshaller.ConvertToManaged(bytes))!;

        _names[id] = name;
        return name;
    }

    private static int WithName(string name, ReadOnlySpan<uint> ids, Span<uint> matches, Span<RectI> bounds)
    {
        int count = 0;

        foreach (uint id in ids)
        {
            Display display = new(id);

            if (display.Name != name)
                continue;

            matches[count] = id;
            bounds[count++] = display.NativeBounds();
        }

        return count;
    }

    private static void ThrowIfUnreadable()
    {
        GameThread.ThrowIfNotCurrent();

        if (!NativeSession.Started)
            throw new InvalidOperationException("The screens are read only while the game runs. Use them from Initialize until it exits.");
    }
}
