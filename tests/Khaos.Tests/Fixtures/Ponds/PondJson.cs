// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Tests.Fixtures.Ponds;

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(PondLevel))]
internal sealed partial class PondJson : JsonSerializerContext;
