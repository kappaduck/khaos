// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Gives the files with an extension to an <see cref="IAssetLoader{T}"/> of your game, so a class marked
/// <see cref="AssetFolderAttribute"/> names them.
/// </summary>
/// <remarks>
/// The longest extension wins, so a loader of <c>.height.png</c> leaves the other images to Khaos. Add it more than once
/// for a loader that reads several extensions.
/// </remarks>
/// <param name="extension">The extension with its dot, such as <c>.pond</c> or <c>.level.json</c>.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class AssetLoaderAttribute(string extension) : Attribute
{
    /// <summary>
    /// Gets the extension with its dot.
    /// </summary>
    public string Extension { get; } = extension;
}
