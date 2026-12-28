// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics.Rendering;
using KappaDuck.Khaos.Mathematics;
using System.Reflection;

[assembly: AssemblyMetadata("KhaosAssetsSource", KappaDuck.Khaos.Tests.Hosting.Engine.KhaosEngineAssetsTests.Source)]

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

[NotInParallel(Sequential.Engine)]
internal sealed class KhaosEngineAssetsTests : IDisposable
{
    internal const string Source = "followed-assets";

    private const string Followed = "assets/followed.png";

    private readonly Mock<Game2D> _game = Game2D.Mock("Test", 1280, 720);
    private readonly DirectoryInfo _source = Directory.CreateDirectory(Source);

    public KhaosEngineAssetsTests()
    {
        File.Copy(TestAssets.FullPathOf(TestAssets.Quadrants), TestAssets.FullPathOf(Followed), true);
    }

    public void Dispose()
    {
        _source.Delete(true);
        File.Delete(TestAssets.FullPathOf(Followed));
    }

    [Test]
    [Timeout(10_000)]
    public async Task StartShouldFollowTheAssetsOfTheProject(CancellationToken cancellationToken)
    {
        using RunningLoop loop = TestEngine.Start(_game);
        Texture texture = _game.Object.Assets.Load(Asset.Image(Followed));

        File.Copy(TestAssets.FullPathOf(TestAssets.LargeQuadrants), Path.Combine(Source, "followed.png"));

        while (texture.Size.Width == TestAssets.QuadrantsSize)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _ = loop.Iterate();
        }

        await texture.Size.Should().BeEqualTo(new SizeI(8, 8));
    }
}
