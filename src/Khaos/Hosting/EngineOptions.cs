// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting;

/// <summary>
/// How Khaos starts.
/// </summary>
public sealed class EngineOptions
{
    internal const string NativeSection = "native";
    internal const string Section = "engine";

    /// <summary>
    /// The low-level settings of Khaos, by name, such as <c>SDL_VIDEO_ALLOW_SCREENSAVER</c>. Empty by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>engine:native:SDL_VIDEO_ALLOW_SCREENSAVER</c>. An environment variable with the same
    /// name wins over it.
    /// </remarks>
    public IDictionary<string, string> Native { get; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// What opens the window of the game. <see cref="VideoDriver.Auto"/> by default.
    /// </summary>
    /// <remarks>
    /// In the settings, it is <c>engine:videoDriver</c>. When the computer does not have it, Khaos picks another one
    /// and writes a warning.
    /// </remarks>
    public VideoDriver VideoDriver { get; set; }
}
