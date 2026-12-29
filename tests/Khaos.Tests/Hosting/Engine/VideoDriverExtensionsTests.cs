// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

internal sealed class VideoDriverExtensionsTests
{
    [Test]
    [Arguments(VideoDriver.Wayland, "wayland")]
    [Arguments(VideoDriver.X11, "x11")]
    [Arguments(VideoDriver.Offscreen, "offscreen")]
    public async Task NameShouldBeTheNameTheEngineKnows(VideoDriver driver, string native)
    {
        await driver.Name.Should().BeEqualTo(native);
    }

    [Test]
    public async Task NameShouldThrowForAuto()
    {
        await Assert.That(static () => VideoDriver.Auto.Name)
                    .ThrowsExactly<ArgumentOutOfRangeException>();
    }
}
