// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text.Json.Serialization;

namespace KappaDuck.Khaos.Tools.Mutation;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(CheckRunCreation))]
[JsonSerializable(typeof(CheckRunUpdate))]
[JsonSerializable(typeof(CheckRun))]
internal sealed partial class CheckRunJsonContext : JsonSerializerContext;
