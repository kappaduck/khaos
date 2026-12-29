// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Graphics.Rendering;

namespace KappaDuck.Khaos.Tests.Graphics.Rendering;

internal sealed class RenderDriverExtensionsTests
{
    [Test]
    [Arguments(RenderDriver.Direct3D11, "direct3d11")]
    [Arguments(RenderDriver.Direct3D12, "direct3d12")]
    [Arguments(RenderDriver.OpenGL, "opengl")]
    [Arguments(RenderDriver.OpenGLES2, "opengles2")]
    [Arguments(RenderDriver.Vulkan, "vulkan")]
    [Arguments(RenderDriver.Gpu, "gpu")]
    [Arguments(RenderDriver.Software, "software")]
    public async Task NameShouldBeTheNameTheEngineKnows(RenderDriver driver, string native)
    {
        await driver.Name.Should().BeEqualTo(native);
    }

    [Test]
    public async Task NameShouldThrowForAuto()
    {
        await Assert.That(static () => RenderDriver.Auto.Name)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }
}
