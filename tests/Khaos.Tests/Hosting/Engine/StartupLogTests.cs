// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using Microsoft.Extensions.Logging;

namespace KappaDuck.Khaos.Tests.Hosting.Engine;

internal sealed class StartupLogTests : IDisposable
{
    private const string Category = "KappaDuck.Khaos.Hosting";

    private readonly LogRecorder _logs = new();

    public void Dispose() => _logs.Dispose();

    [Test]
    public async Task WriteShouldLogTheVersionWithoutItsCommit()
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Information);

        StartupLog.Write(loggers.CreateLogger(Category), NativeNames.OffscreenVideoDriver, NativeNames.SoftwareRenderer);

        RecordedLog started = _logs.Entries.Single();
        await started.Message.Should().NotContain("+");
    }

    [Test]
    public async Task WriteShouldLogTheDriversByTheirNames()
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Information);

        StartupLog.Write(loggers.CreateLogger(Category), NativeNames.OffscreenVideoDriver, NativeNames.SoftwareRenderer);

        RecordedLog started = _logs.Entries.Single();
        await started.Message.Should().Contain("started on Offscreen with Software (native ");
    }

    [Test]
    [Arguments("windows", "Windows")]
    [Arguments("wayland", "Wayland")]
    [Arguments("x11", "X11")]
    [Arguments("emscripten", "Browser")]
    [Arguments("kmsdrm", "kmsdrm")]
    [Arguments(null, "unknown")]
    public async Task WriteShouldNameTheVideoDriver(string? native, string shown)
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Information);

        StartupLog.Write(loggers.CreateLogger(Category), native, NativeNames.SoftwareRenderer);

        RecordedLog started = _logs.Entries.Single();
        await started.Message.Should().Contain($"started on {shown} with ");
    }

    [Test]
    [Arguments("direct3d11", "Direct3D 11")]
    [Arguments("direct3d12", "Direct3D 12")]
    [Arguments("opengl", "OpenGL")]
    [Arguments("opengles2", "OpenGL ES 2")]
    [Arguments("vulkan", "Vulkan")]
    [Arguments("gpu", "GPU")]
    [Arguments("metal", "metal")]
    [Arguments(null, "unknown")]
    public async Task WriteShouldNameTheRenderer(string? native, string shown)
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Information);

        StartupLog.Write(loggers.CreateLogger(Category), NativeNames.OffscreenVideoDriver, native);

        RecordedLog started = _logs.Entries.Single();
        await started.Message.Should().Contain($" with {shown} (native ");
    }

    [Test]
    public async Task WriteShouldLogNothingBelowInformation()
    {
        using ILoggerFactory loggers = _logs.Factory(LogLevel.Warning);

        StartupLog.Write(loggers.CreateLogger(Category), NativeNames.OffscreenVideoDriver, NativeNames.SoftwareRenderer);

        await _logs.Entries.Should().BeEmpty();
    }
}
