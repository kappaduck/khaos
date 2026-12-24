// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using KappaDuck.Khaos.Windowing;

namespace KappaDuck.Khaos.Testing.Engine;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class MultipleScreensOnlyAttribute() : SkipAttribute("The test needs a second screen.")
{
    private static readonly Lazy<bool> _hasASecondScreen = new(CountScreens);

    public override Task<bool> ShouldSkip(TestRegisteredContext context)
        => Task.FromResult(VideoDriverSetup.Offscreen || !_hasASecondScreen.Value);

    private static bool CountScreens()
    {
        using NativeSession _ = TestEngine.StartSession(new AppMetadata { Name = "Rubber Duck!" });
        return Display.GetAll().Count > 1;
    }
}
