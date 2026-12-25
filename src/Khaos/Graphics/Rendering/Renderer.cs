// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Graphics.Rendering;

internal sealed partial class Renderer : IDisposable
{
    private SizeI _gameSize;
    private SDL_Renderer* _handle;
    private Scaling _scaling = Scaling.Disabled;

    /// <safety>
    /// <paramref name="handle"/> must be a renderer SDL created that is not destroyed yet.
    /// The renderer becomes its only owner and destroys it in Dispose: nothing else destroys it.
    /// </safety>
    private unsafe Renderer(SDL_Renderer* handle) => _handle = handle;

    internal SDL_Renderer* Handle
    {
        get
        {
            GameThread.ThrowIfElsewhere();
            return _handle is null ? throw new InvalidOperationException("The game has exited, so it cannot draw anymore.") : _handle;
        }
    }

    internal bool HasBars { get; private set; }

    internal Color LetterboxColor { get; private set; } = Color.Black;

    internal string? Name => unsafe (SDL3.GetRendererName(Handle));

    internal bool PixelArt { get; private set; }

    internal float PixelsPerUnit { get; private set; } = 1f;

    public void Dispose()
    {
        if (_handle is null)
            return;

        unsafe
        {
            SDL3.DestroyRenderer(_handle);
        }

        _handle = null;
    }

    internal static Renderer Create(Window window, VSync vsync, RenderDriver driver, ILogger<Renderer> logger, ILogger drivers)
    {
        Renderer renderer = unsafe (new Renderer(CreateHandle(window, driver, drivers)));

        if (OperatingSystem.IsBrowser())
            vsync = VSync.Enabled;

        if (!TrySetVSync(renderer.Handle, vsync) && TrySetVSync(renderer.Handle, VSync.Enabled))
            VSyncFellBackToEveryRefresh(logger, vsync);

        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderDrawBlendMode(renderer.Handle, SDL_BlendMode.Blend)));

        return renderer;

        static bool TrySetVSync(SDL_Renderer* handle, VSync vsync) => unsafe (SDL3.SetRenderVSync(handle, vsync.Interval));
    }

    internal static SDL_RendererLogicalPresentation PresentationOf(Scaling scaling) => scaling switch
    {
        Scaling.Letterbox => SDL_RendererLogicalPresentation.Letterbox,
        Scaling.IntegerScale => SDL_RendererLogicalPresentation.IntegerScale,
        Scaling.Overscan => SDL_RendererLogicalPresentation.Overscan,
        Scaling.Stretch => SDL_RendererLogicalPresentation.Stretch,
        Scaling.Disabled => SDL_RendererLogicalPresentation.Disabled,
        _ => throw new ArgumentOutOfRangeException(nameof(scaling), scaling, "The scaling must be Letterbox, IntegerScale, Overscan, Stretch or Disabled.")
    };

    internal static SDL_ScaleMode ScaleModeOf(bool pixelArt) => pixelArt ? SDL_ScaleMode.PixelArt : SDL_ScaleMode.Linear;

    internal void FollowTheWindow(float pixelDensity)
    {
        if (_scaling == Scaling.Disabled)
        {
            SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderScale(Handle, pixelDensity, pixelDensity)));
            PixelsPerUnit = pixelDensity;

            return;
        }

        MeasureTheGame();
    }

    internal void Present() => SDL3.ThrowIfFailed(unsafe (SDL3.RenderPresent(Handle)));

    internal void ToDrawUnits(ref SDL_Event native)
        => SDL3.ThrowIfFailed(unsafe (SDL3.ConvertEventToRenderCoordinates(Handle, ref native)));

    internal void UseGameSize(SizeI size, Scaling scaling, Color letterboxColor)
    {
        SDL_RendererLogicalPresentation presentation = PresentationOf(scaling);
        SizeI presented = scaling == Scaling.Disabled ? default : size;

        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderLogicalPresentation(Handle, presented.Width, presented.Height, presentation)));

        HasBars = false;
        LetterboxColor = letterboxColor;
        _gameSize = size;
        _scaling = scaling;

        if (scaling != Scaling.Disabled)
            MeasureTheGame();
    }

    internal void UsePixelArt(bool pixelArt)
    {
        SDL_ScaleMode mode = ScaleModeOf(pixelArt);

        SDL3.ThrowIfFailed(unsafe (SDL3.SetDefaultTextureScaleMode(Handle, mode)));

        PixelArt = pixelArt;
    }

    private static SDL_Renderer* CreateHandle(Window window, RenderDriver driver, ILogger drivers)
    {
        SDL_Window* handle = window.Handle;

        if (driver == RenderDriver.Auto || !NativeHints.TrySet(SDL3.RenderDriver, driver.Name, drivers))
            return SDL3.ThrowIfNull(unsafe (SDL3.CreateRenderer(handle, null)));

        SDL_Renderer* chosen = unsafe (SDL3.CreateRenderer(handle, null));

        if (!SDL3.Failed(chosen is not null, out string? reason))
            return chosen;

        RenderDriverMissing(drivers, driver.Name, reason);
        return SDL3.ThrowIfNull(unsafe (SDL3.CreateRenderer(handle, string.Empty)));
    }

    private void MeasureTheGame()
    {
        SDL_Renderer* handle = Handle;

        SDL3.ThrowIfFailed(unsafe (SDL3.SetRenderScale(handle, 1f, 1f)));
        SDL3.ThrowIfFailed(unsafe (SDL3.GetRenderLogicalPresentationRect(handle, out Rect area)));

        PixelsPerUnit = MathF.Max(area.Width / _gameSize.Width, area.Height / _gameSize.Height);
        HasBars = area.X > 0f || area.Y > 0f;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The setting graphics:renderDriver asks for {Driver}, which this computer does not support ({Reason}). Khaos picks another one.")]
    private static partial void RenderDriverMissing(ILogger logger, string driver, string reason);

    [LoggerMessage(Level = LogLevel.Information, Message = "The graphics driver does not support VSync {VSync}: the game waits for every refresh of the screen instead.")]
    private static partial void VSyncFellBackToEveryRefresh(ILogger logger, VSync vsync);
}
