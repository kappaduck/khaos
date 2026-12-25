// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Testing.Engine;

internal static class VideoDriverSetup
{
    private const string Default = "default";
    private const string Parameter = "video-driver";

    internal static string? Driver { get; } = GetDriver();

    internal static bool Offscreen => string.Equals(Driver, NativeNames.OffscreenVideoDriver, StringComparison.OrdinalIgnoreCase);

    [Before(TestSession)]
    public static void Setup()
    {
        if (string.IsNullOrEmpty(Driver))
        {
            SDLEnvironment.Unset(NativeNames.VideoDriver);
            return;
        }

        SDLEnvironment.Set(NativeNames.VideoDriver, Driver);

        if (!Offscreen)
            return;

        SDLEnvironment.Set(NativeNames.FramebufferAcceleration, "0");
        SDLEnvironment.Set(NativeNames.VulkanLibrary, "none");
        RestoreRenderDriver();
    }

    internal static void RestoreRenderDriver()
    {
        if (Offscreen)
        {
            SDLEnvironment.Set(NativeNames.RenderDriver, NativeNames.SoftwareRenderer);
        }
        else
        {
            SDLEnvironment.Unset(NativeNames.RenderDriver);
        }
    }

    private static string? GetDriver()
    {
        string driver = TestContext.Parameters.TryGetValue(Parameter, out List<string>? values) && values.Count > 0
            ? values[^1]
            : NativeNames.OffscreenVideoDriver;

        return string.Equals(driver, Default, StringComparison.OrdinalIgnoreCase) ? null : driver;
    }
}
