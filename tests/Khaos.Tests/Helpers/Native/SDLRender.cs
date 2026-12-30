// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Interop.SDL;
using KappaDuck.Khaos.Interop.SDL.Primitives;
using KappaDuck.Khaos.Mathematics;
using KappaDuck.Khaos.Windowing;
using System.Numerics;
using System.Runtime.InteropServices;

namespace KappaDuck.Khaos.Tests.Helpers.Native;

internal static partial class SDLRender
{
    extension(Renderer renderer)
    {
        internal Color ReadPixel(int x, int y) => unsafe (ReadPixel(renderer.Handle, x, y));
    }

    internal static Color ReadPixel(Window window, int x, int y) => unsafe (ReadPixel(SDL3.ThrowIfNull(GetRenderer(window.Handle)), x, y));

    internal static SizeI ReadGameSize(Window window)
    {
        unsafe
        {
            return ReadPresentation(SDL3.ThrowIfNull(GetRenderer(window.Handle))).GameSize;
        }
    }

    internal static SDL_RendererLogicalPresentation ReadPresentation(Window window)
    {
        unsafe
        {
            return ReadPresentation(SDL3.ThrowIfNull(GetRenderer(window.Handle))).Presentation;
        }
    }

    internal static string? NameOf(Window window)
    {
        unsafe
        {
            return SDL3.GetRendererName(SDL3.ThrowIfNull(GetRenderer(window.Handle)));
        }
    }

    internal static SDL_BlendMode ReadBlendMode(Texture texture)
    {
        unsafe
        {
            if (!GetTextureBlendMode(texture.Handle, out SDL_BlendMode mode))
                throw new InvalidOperationException("SDL_GetTextureBlendMode could not read the blend mode of the texture.");

            return mode;
        }
    }

    internal static SDL_BlendMode ReadDrawBlendMode(Renderer renderer)
    {
        unsafe
        {
            if (!GetRenderDrawBlendMode(renderer.Handle, out SDL_BlendMode mode))
                throw new InvalidOperationException("SDL_GetRenderDrawBlendMode could not read the blend mode of the renderer.");

            return mode;
        }
    }

    internal static SDL_ScaleMode ReadDefaultScaleMode(Renderer renderer)
    {
        unsafe
        {
            if (!GetDefaultTextureScaleMode(renderer.Handle, out SDL_ScaleMode mode))
                throw new InvalidOperationException("SDL_GetDefaultTextureScaleMode could not read the scale mode of the renderer.");

            return mode;
        }
    }

    internal static SDL_ScaleMode ReadScaleMode(Texture texture)
    {
        unsafe
        {
            if (!GetTextureScaleMode(texture.Handle, out SDL_ScaleMode mode))
                throw new InvalidOperationException("SDL_GetTextureScaleMode could not read the scale mode of the texture.");

            return mode;
        }
    }

    internal static Vector2 ReadScale(Renderer renderer)
    {
        unsafe
        {
            if (!GetRenderScale(renderer.Handle, out float x, out float y))
                throw new InvalidOperationException("SDL_GetRenderScale could not read the scale of the renderer.");

            return new Vector2(x, y);
        }
    }

    internal static Vector2 ReadScale(Window window)
    {
        unsafe
        {
            if (!GetRenderScale(SDL3.ThrowIfNull(GetRenderer(window.Handle)), out float x, out float y))
                throw new InvalidOperationException("SDL_GetRenderScale could not read the scale of the renderer.");

            return new Vector2(x, y);
        }
    }

    internal static int ReadVSync(Renderer renderer) => unsafe (ReadVSync(renderer.Handle));

    internal static int ReadVSync(Window window) => unsafe (ReadVSync(SDL3.ThrowIfNull(GetRenderer(window.Handle))));

    internal static void WriteScale(Window window, float scale)
    {
        unsafe
        {
            if (!SDL3.SetRenderScale(SDL3.ThrowIfNull(GetRenderer(window.Handle)), scale, scale))
                throw new InvalidOperationException("SDL_SetRenderScale could not change the scale of the renderer.");
        }
    }

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    private static unsafe Color ReadPixel(SDL_Renderer* renderer, int x, int y)
    {
        unsafe
        {
            (SizeI gameSize, SDL_RendererLogicalPresentation presentation) = ReadPresentation(renderer);

            // SDL reads the viewport only, which is the game without its bars: the whole window is read with the
            // presentation off.
            WritePresentation(renderer, default, SDL_RendererLogicalPresentation.Disabled);

            SDL_Surface* surface = RenderReadPixels(renderer, null);

            WritePresentation(renderer, gameSize, presentation);

            if (surface is null)
                throw new InvalidOperationException("SDL_RenderReadPixels could not read the render target.");

            try
            {
                if (!ReadSurfacePixel(surface, x, y, out byte r, out byte g, out byte b, out byte a))
                    throw new InvalidOperationException($"SDL_ReadSurfacePixel could not read the pixel at ({x}, {y}).");

                return new Color(r, g, b, a);
            }
            finally
            {
                DestroySurface(surface);
            }
        }
    }

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    private static unsafe int ReadVSync(SDL_Renderer* renderer)
    {
        unsafe
        {
            if (!GetRenderVSync(renderer, out int vsync))
                throw new InvalidOperationException("SDL_GetRenderVSync could not read the VSync of the renderer.");

            return vsync;
        }
    }

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    private static unsafe (SizeI GameSize, SDL_RendererLogicalPresentation Presentation) ReadPresentation(SDL_Renderer* renderer)
    {
        unsafe
        {
            if (!GetRenderLogicalPresentation(renderer, out int width, out int height, out SDL_RendererLogicalPresentation presentation))
                throw new InvalidOperationException("SDL_GetRenderLogicalPresentation could not read the presentation of the renderer.");

            return (new SizeI(width, height), presentation);
        }
    }

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    private static unsafe void WritePresentation(SDL_Renderer* renderer, SizeI gameSize, SDL_RendererLogicalPresentation presentation)
    {
        unsafe
        {
            if (!SDL3.SetRenderLogicalPresentation(renderer, gameSize.Width, gameSize.Height, presentation))
                throw new InvalidOperationException("SDL_SetRenderLogicalPresentation could not change the presentation of the renderer.");
        }
    }

    /// <safety>
    /// <paramref name="surface"/> must be a surface SDL created that is not destroyed yet.
    /// Nothing uses <paramref name="surface"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_DestroySurface")]
    private static unsafe partial void DestroySurface(SDL_Surface* surface);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetDefaultTextureScaleMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetDefaultTextureScaleMode(SDL_Renderer* renderer, out SDL_ScaleMode scaleMode);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetRenderDrawBlendMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetRenderDrawBlendMode(SDL_Renderer* renderer, out SDL_BlendMode blendMode);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetRenderLogicalPresentation")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetRenderLogicalPresentation(SDL_Renderer* renderer, out int width, out int height, out SDL_RendererLogicalPresentation mode);

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetRenderer")]
    private static unsafe partial SDL_Renderer* GetRenderer(SDL_Window* window);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetRenderScale")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetRenderScale(SDL_Renderer* renderer, out float scaleX, out float scaleY);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetRenderVSync")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetRenderVSync(SDL_Renderer* renderer, out int vsync);

    /// <safety>
    /// <paramref name="texture"/> must be a texture SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetTextureBlendMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetTextureBlendMode(SDL_Texture* texture, out SDL_BlendMode blendMode);

    /// <safety>
    /// <paramref name="texture"/> must be a texture SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetTextureScaleMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool GetTextureScaleMode(SDL_Texture* texture, out SDL_ScaleMode scaleMode);

    /// <safety>
    /// <paramref name="surface"/> must be a surface SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_ReadSurfacePixel")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static unsafe partial bool ReadSurfacePixel(SDL_Surface* surface, int x, int y, out byte r, out byte g, out byte b, out byte a);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// <paramref name="rect"/> must be null or point to a rectangle. A null rectangle reads the whole target.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RenderReadPixels")]
    private static unsafe partial SDL_Surface* RenderReadPixels(SDL_Renderer* renderer, RectI* rect);

    private readonly struct SDL_Surface;
}
