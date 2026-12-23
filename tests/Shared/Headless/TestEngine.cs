// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Hosting.Engine;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Testing.Headless;

internal static class TestEngine
{
    internal static NativeSession StartSession(AppMetadata metadata, EngineOptions? engine = null)
        => NativeSession.Start(metadata, engine ?? new EngineOptions(), NullLogger.Instance);
}
