// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

internal sealed class DiagnosticsFeatureTests
{
    [Test]
    public async Task IsSupportedShouldBeTrueWhenTheGameSetsNoSwitch()
    {
        await DiagnosticsFeature.IsSupported.Should().BeTrue();
    }
}
