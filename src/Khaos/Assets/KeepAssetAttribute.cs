// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Keeps a file or a folder that no code names, so the build does not say that nothing uses it.
/// </summary>
/// <remarks>
/// Put it on the class marked <see cref="AssetFolderAttribute"/>, several times if you need to.
/// </remarks>
/// <param name="path">The path of the file or of the folder, such as <c>assets/levels</c>.</param>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class KeepAssetAttribute(string path) : Attribute
{
    /// <summary>
    /// The path of the file or of the folder, from the folder of the game.
    /// </summary>
    public string Path { get; } = path;
}
