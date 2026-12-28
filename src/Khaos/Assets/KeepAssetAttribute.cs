// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Says that a file or a folder stays in the assets even when no code uses its name, on a class marked
/// <see cref="AssetFolderAttribute"/>. Khaos then does not report it as unused.
/// </summary>
/// <param name="path">The path of the file or of the folder, such as <c>assets/levels</c>.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class KeepAssetAttribute(string path) : Attribute
{
    /// <summary>
    /// Gets the path of the file or of the folder, from the folder of the game.
    /// </summary>
    public string Path { get; } = path;
}
