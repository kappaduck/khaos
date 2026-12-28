// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;
using KappaDuck.Khaos.Graphics;
using KappaDuck.Khaos.Input;
using KappaDuck.Khaos.Windowing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace KappaDuck.Khaos.Hosting.Engine;

internal sealed record EngineArguments
{
    internal AssetLibrary Assets { get; init; } = new();

    internal TimeProvider Clock { get; init; } = TimeProvider.System;

    internal EngineOptions Engine { get; init; } = new();

    internal required Game2D Game { get; init; }

    internal GraphicsOptions Graphics { get; init; } = new();

    internal Keyboard Keyboard { get; init; } = new();

    internal Mouse Mouse { get; init; } = new();

    internal ILoggerFactory Loggers { get; init; } = NullLoggerFactory.Instance;

    internal LoopOptions Loop { get; init; } = new();

    internal IDisposable? Services { get; init; }

    internal Window Window { get; init; } = new();

    internal WindowOptions WindowOptions { get; init; } = new();
}
