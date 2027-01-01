// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Names an image that is not drawn yet. The game shows a magenta checker until the file is there.
/// </summary>
/// <remarks>
/// Put it on the class marked <see cref="AssetFolderAttribute"/>, once for each image.
/// </remarks>
/// <param name="path">The path that the image will have, such as <c>assets/sprites/boss.png</c>.</param>
/// <param name="width">The width that the image will have, in pixels.</param>
/// <param name="height">The height that the image will have, in pixels.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class PlaceholderImageAttribute(string path, int width, int height) : Attribute
{
    /// <summary>
    /// The height that the image will have, in pixels.
    /// </summary>
    public int Height { get; } = height;

    /// <summary>
    /// The path that the image will have, from the folder of the game.
    /// </summary>
    public string Path { get; } = path;

    /// <summary>
    /// The width that the image will have, in pixels.
    /// </summary>
    public int Width { get; } = width;
}
