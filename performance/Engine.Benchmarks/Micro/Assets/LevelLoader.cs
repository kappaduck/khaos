// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using KappaDuck.Khaos.Assets;

namespace KappaDuck.Khaos.Benchmarks.Micro.Assets;

internal sealed class LevelLoader() : JsonAssetLoader<Level>(LevelJson.Default.Level);
