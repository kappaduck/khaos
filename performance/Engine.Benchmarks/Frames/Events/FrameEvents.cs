// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Events;

namespace KappaDuck.Khaos.Benchmarks.Frames.Events;

internal readonly record struct ScoreChanged(int Points);

[CustomEvents(typeof(ScoreChanged))]
internal readonly partial struct FrameEvents;
