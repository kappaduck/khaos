// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Hosting.Engine;

internal static class DiagnosticsFeature
{
    private const string Switch = "KappaDuck.Khaos.Diagnostics.IsSupported";

    [FeatureSwitchDefinition(Switch)]
    internal static bool IsSupported { get; } = !AppContext.TryGetSwitch(Switch, out bool supported) || supported;
}
