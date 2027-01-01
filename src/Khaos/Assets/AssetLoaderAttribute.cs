// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Says which files an <see cref="IAssetLoader{T}"/> of your game reads, by the end of their name.
/// </summary>
/// <remarks>
/// Put it several times for several kinds of files. The longest one wins, so <c>.height.png</c> leaves the other images
/// to Khaos.
/// </remarks>
/// <param name="extension">The end of the name, with its dot, such as <c>.pond</c> or <c>.level.json</c>.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class AssetLoaderAttribute(string extension) : Attribute
{
    /// <summary>
    /// The end of the name of the files, with its dot.
    /// </summary>
    public string Extension { get; } = extension;
}
