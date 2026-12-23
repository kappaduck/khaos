// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Engine;

internal static class VideoDriverExtensions
{
    extension(VideoDriver driver)
    {
        internal string Name => driver switch
        {
            VideoDriver.Wayland => "wayland",
            VideoDriver.X11 => "x11",
            VideoDriver.Offscreen => "offscreen",
            _ => throw new ArgumentOutOfRangeException(nameof(driver), driver, "Only a driver the game chose has a native name.")
        };
    }
}
