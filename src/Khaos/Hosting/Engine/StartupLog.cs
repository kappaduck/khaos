// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Logging;
using System.Globalization;
using System.Reflection;

namespace KappaDuck.Khaos.Hosting.Engine;

internal static partial class StartupLog
{
    private const string Unknown = "unknown";

    internal static void Write(ILogger logger, string? videoDriver, string? renderer)
    {
        if (!logger.IsEnabled(LogLevel.Information))
            return;

        string version = KhaosVersion();
        string video = VideoDriverNameOf(videoDriver);
        string render = RendererNameOf(renderer);
        string native = NativeVersion();

        Started(logger, version, video, render, native);
    }

    private static string KhaosVersion()
    {
        string? version = typeof(StartupLog).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

        if (version is null)
            return Unknown;

        int commit = version.IndexOf('+', StringComparison.Ordinal);
        return commit < 0 ? version : version[..commit];
    }

    private static string NativeVersion()
    {
        int version = SDL3.GetVersion();

        return string.Create(CultureInfo.InvariantCulture, $"{version / 1_000_000}.{version / 1_000 % 1_000}.{version % 1_000}");
    }

    private static string RendererNameOf(string? native) => native switch
    {
        "direct3d11" => "Direct3D 11",
        "direct3d12" => "Direct3D 12",
        "opengl" => "OpenGL",
        "opengles2" => "OpenGL ES 2",
        "vulkan" => "Vulkan",
        "gpu" => "GPU",
        "software" => "Software",
        null => Unknown,
        _ => native
    };

    private static string VideoDriverNameOf(string? native) => native switch
    {
        "windows" => "Windows",
        "wayland" => "Wayland",
        "x11" => "X11",
        "offscreen" => "Offscreen",
        "emscripten" => "Browser",
        null => Unknown,
        _ => native
    };

    [LoggerMessage(Level = LogLevel.Information, SkipEnabledCheck = true, Message = "Khaos {Version} started on {VideoDriver} with {Renderer} (native {NativeVersion}).")]
    private static partial void Started(ILogger logger, string version, string videoDriver, string renderer, string nativeVersion);
}
