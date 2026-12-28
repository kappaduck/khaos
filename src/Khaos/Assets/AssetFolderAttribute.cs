// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Diagnostics;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Gives a <see langword="static partial"/> class a name for each file of a folder, such as <c>Assets.Sprites.Duck</c> for
/// <c>assets/sprites/duck.png</c>.
/// </summary>
/// <remarks>
/// Name the class <c>Assets</c>, and <see cref="Game2D.Assets"/> has the names too, so a game writes
/// <c>Assets.Load(Assets.Sprites.Duck)</c>. A game can have several of these classes. Each file is named by the one with the
/// closest folder.
/// </remarks>
/// <param name="path">The path of the folder from the folder of the game, such as <c>assets</c> or <c>assets/sprites</c>.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
[Conditional("KHAOS_ASSETS_METADATA")]
public sealed class AssetFolderAttribute(string path) : Attribute
{
    /// <summary>
    /// Gets the path of the folder from the folder of the game.
    /// </summary>
    public string Path { get; } = path;
}
