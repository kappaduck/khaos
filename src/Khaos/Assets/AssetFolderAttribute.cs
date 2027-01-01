// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Gives a name to each file of a folder, such as <c>Assets.Sprites.Duck</c> for <c>assets/sprites/duck.png</c>.
/// </summary>
/// <remarks>
/// Put it on a <see langword="static partial"/> class named <c>Assets</c>, so that your game can write
/// <c>Assets.Load(Assets.Sprites.Duck)</c>. A game can have several of these classes, and each file has its name in the
/// one with the closest folder.
/// </remarks>
/// <param name="path">The path of the folder from the folder of the game, such as <c>assets</c>.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class AssetFolderAttribute(string path) : Attribute
{
    /// <summary>
    /// The path of the folder, from the folder of the game.
    /// </summary>
    public string Path { get; } = path;
}
