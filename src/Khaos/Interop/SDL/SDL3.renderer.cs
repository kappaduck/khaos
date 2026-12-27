// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Interop.SDL.Marshalling;
using KappaDuck.Khaos.Mathematics;

namespace KappaDuck.Khaos.Interop.SDL;

internal static partial class SDL3
{
    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_ConvertEventToRenderCoordinates")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool ConvertEventToRenderCoordinates(SDL_Renderer* renderer, ref SDL_Event e);

    /// <safety>
    /// <paramref name="window"/> must be a window SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_CreateRenderer", StringMarshalling = StringMarshalling.Utf8)]
    internal static unsafe partial SDL_Renderer* CreateRenderer(SDL_Window* window, string? name);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// <paramref name="surface"/> must be a surface SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_CreateTextureFromSurface")]
    internal static unsafe partial SDL_Texture* CreateTextureFromSurface(SDL_Renderer* renderer, SDL_Surface* surface);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// Nothing uses <paramref name="renderer"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_DestroyRenderer")]
    internal static unsafe partial void DestroyRenderer(SDL_Renderer* renderer);

    /// <safety>
    /// <paramref name="texture"/> must be a texture SDL created that is not destroyed yet.
    /// Nothing uses <paramref name="texture"/> once this returns.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_DestroyTexture")]
    internal static unsafe partial void DestroyTexture(SDL_Texture* texture);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetRendererName")]
    [return: MarshalUsing(typeof(BorrowedUtf8StringMarshaller))]
    internal static unsafe partial string? GetRendererName(SDL_Renderer* renderer);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetRenderLogicalPresentationRect")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool GetRenderLogicalPresentationRect(SDL_Renderer* renderer, out Rect rect);

    /// <safety>
    /// <paramref name="texture"/> must be a texture SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_GetTextureSize")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool GetTextureSize(SDL_Texture* texture, out float width, out float height);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RenderClear")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool RenderClear(SDL_Renderer* renderer);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// <paramref name="rect"/> must be null, which fills the whole target, or point to a rectangle.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RenderFillRect")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool RenderFillRect(SDL_Renderer* renderer, Rect* rect);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// <paramref name="texture"/> must be null or a texture of <paramref name="renderer"/> that is not destroyed yet.
    /// <paramref name="vertices"/> must start <paramref name="vertexCount"/> vertices.
    /// <paramref name="indices"/> must start <paramref name="indexCount"/> indices, each less than
    /// <paramref name="vertexCount"/>.
    /// SDL copies the vertices and the indices before it returns, so they only have to live for the call.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RenderGeometry")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool RenderGeometry(SDL_Renderer* renderer, SDL_Texture* texture, in SDL_Vertex vertices, int vertexCount, in int indices, int indexCount);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// <paramref name="texture"/> must be null or a texture of <paramref name="renderer"/> that is not destroyed yet.
    /// <paramref name="vertices"/> must start <paramref name="vertexCount"/> vertices.
    /// <paramref name="indices"/> must be null, with an <paramref name="indexCount"/> of 0. SDL then takes the vertices three by three.
    /// SDL copies the vertices before it returns, so they only have to live for the call.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RenderGeometry")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool RenderGeometry(SDL_Renderer* renderer, SDL_Texture* texture, in SDL_Vertex vertices, int vertexCount, int* indices, int indexCount);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_RenderPresent")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool RenderPresent(SDL_Renderer* renderer);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetDefaultTextureScaleMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetDefaultTextureScaleMode(SDL_Renderer* renderer, SDL_ScaleMode scaleMode);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetRenderDrawBlendMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetRenderDrawBlendMode(SDL_Renderer* renderer, SDL_BlendMode blendMode);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetRenderDrawColor")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetRenderDrawColor(SDL_Renderer* renderer, byte r, byte g, byte b, byte a);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetRenderLogicalPresentation")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetRenderLogicalPresentation(SDL_Renderer* renderer, int width, int height, SDL_RendererLogicalPresentation mode);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetRenderScale")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetRenderScale(SDL_Renderer* renderer, float scaleX, float scaleY);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// <paramref name="rect"/> must be <see langword="null"/>, for the whole target, or point to a readable
    /// <see cref="RectI"/>, whose layout matches <c>SDL_Rect</c>, with a width and a height of 0 or more.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetRenderViewport")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetRenderViewport(SDL_Renderer* renderer, RectI* rect);

    /// <safety>
    /// <paramref name="renderer"/> must be a renderer SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetRenderVSync")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetRenderVSync(SDL_Renderer* renderer, int vsync);

    /// <safety>
    /// <paramref name="texture"/> must be a texture SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetTextureBlendMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetTextureBlendMode(SDL_Texture* texture, SDL_BlendMode blendMode);

    /// <safety>
    /// <paramref name="texture"/> must be a texture SDL created that is not destroyed yet.
    /// </safety>
    [LibraryImport(nameof(SDL3), EntryPoint = "SDL_SetTextureScaleMode")]
    [return: MarshalAs(UnmanagedType.U1)]
    internal static unsafe partial bool SetTextureScaleMode(SDL_Texture* texture, SDL_ScaleMode scaleMode);
}
