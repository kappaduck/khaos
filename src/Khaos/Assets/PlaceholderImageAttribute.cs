// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Names an image that is not drawn yet, on a class marked <see cref="AssetFolderAttribute"/>. The game shows a magenta
/// checker of its size until the file is there.
/// </summary>
/// <param name="path">The path the image will have, such as <c>assets/sprites/boss.png</c>.</param>
/// <param name="width">The width the image will have, in pixels.</param>
/// <param name="height">The height the image will have, in pixels.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class PlaceholderImageAttribute(string path, int width, int height) : Attribute
{
    /// <summary>
    /// Gets the height the image will have, in pixels.
    /// </summary>
    public int Height { get; } = height;

    /// <summary>
    /// Gets the path the image will have, from the folder of the game.
    /// </summary>
    public string Path { get; } = path;

    /// <summary>
    /// Gets the width the image will have, in pixels.
    /// </summary>
    public int Width { get; } = width;
}
