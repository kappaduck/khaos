// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Hosting;

[NotInParallel(Sequential.Engine)]
internal sealed class KhaosApplicationBuilderExtensionsTests : IDisposable
{
    private readonly TestHost _host = new();

    public KhaosApplicationBuilderExtensionsTests()
    {
        TestHost.ForgetEnvironment();
    }

    public static IEnumerable<Func<Action<KhaosApplicationBuilder>>> Configures { get; } =
    [
        static () => static builder => builder.ConfigureEngine(static _ => { }),
        static () => static builder => builder.ConfigureGraphics(static _ => { }),
        static () => static builder => builder.ConfigureInput(static _ => { }),
        static () => static builder => builder.ConfigureLogging(static _ => { }),
        static () => static builder => builder.ConfigureLoop(static _ => { }),
        static () => static builder => builder.ConfigureWindow(static _ => { })
    ];

    public static IEnumerable<Func<Action<KhaosApplicationBuilder>>> ConfiguresOfNothing { get; } =
    [
        static () => static builder => builder.ConfigureEngine(null!),
        static () => static builder => builder.ConfigureGraphics(null!),
        static () => static builder => builder.ConfigureInput(null!),
        static () => static builder => builder.ConfigureLogging(null!),
        static () => static builder => builder.ConfigureLoop(null!),
        static () => static builder => builder.ConfigureWindow(null!)
    ];

    public void Dispose() => _host.Delete();

    [Test]
    [MethodDataSource(nameof(Configures))]
    public async Task ConfigureShouldRejectAMissingBuilder(Action<KhaosApplicationBuilder> configure)
    {
        await Assert.That(() => configure(null!))
                    .ThrowsExactly<ArgumentNullException>()
                    .WithParameterName("builder");
    }

    [Test]
    [MethodDataSource(nameof(ConfiguresOfNothing))]
    public async Task ConfigureShouldRejectAMissingDelegate(Action<KhaosApplicationBuilder> configure)
    {
        KhaosApplicationBuilder builder = _host.Create();

        await Assert.That(() => configure(builder))
                    .ThrowsExactly<ArgumentNullException>()
                    .WithParameterName("configure");
    }

    [Test]
    public async Task ConfigureConsoleShouldRejectAMissingBuilder()
    {
        ILoggingBuilder logging = null!;

        await Assert.That(() => logging.ConfigureConsole(static _ => { }))
                    .ThrowsExactly<ArgumentNullException>()
                    .WithParameterName("logging");
    }

    [Test]
    public async Task ConfigureConsoleShouldRejectAMissingDelegate()
    {
        KhaosApplicationBuilder builder = _host.Create();

        await Assert.That(() => builder.Logging.ConfigureConsole(null!))
                    .ThrowsExactly<ArgumentNullException>()
                    .WithParameterName("configure");
    }
}
