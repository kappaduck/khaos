// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Graphics.Rendering;

internal static class RenderDriverExtensions
{
    extension(RenderDriver driver)
    {
        internal string Name => driver switch
        {
            RenderDriver.Direct3D11 => "direct3d11",
            RenderDriver.Direct3D12 => "direct3d12",
            RenderDriver.OpenGL => "opengl",
            RenderDriver.OpenGLES2 => "opengles2",
            RenderDriver.Vulkan => "vulkan",
            RenderDriver.Gpu => "gpu",
            RenderDriver.Software => "software",
            _ => throw new ArgumentOutOfRangeException(nameof(driver), driver, "Only a driver the game chose has a native name.")
        };
    }
}
