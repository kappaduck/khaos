// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Benchmarks.Micro.Assets;

[JsonSerializable(typeof(Level))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
internal sealed partial class LevelJson : JsonSerializerContext;
