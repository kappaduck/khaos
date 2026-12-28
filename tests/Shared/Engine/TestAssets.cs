// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Testing.Engine;

internal static class TestAssets
{
    internal const string Broken = "assets/broken.png";
    internal const string Harbor = "assets/harbor.pond";
    internal const string HarborJson = "assets/harbor.level.json";
    internal const string HarborName = "The harbor";
    internal const string LargeQuadrants = "assets/large-quadrants.png";
    internal const string Missing = "assets/missing.png";
    internal const string Opaque = "assets/opaque.png";
    internal const string Quadrants = "assets/quadrants.png";
    internal const int QuadrantsSize = 4;

    internal static string Root => AppContext.BaseDirectory;

    internal static string FullPathOf(string asset) => Path.Combine(Root, asset);
}
