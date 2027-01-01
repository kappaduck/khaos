// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// Reads JSON files into a type of your game, such as a level.
/// </summary>
/// <remarks>
/// Derive a class from it, and mark it with <see cref="AssetLoaderAttribute"/>.
/// </remarks>
/// <typeparam name="T">What a file gives.</typeparam>
/// <param name="type">
/// How to read the type, such as <c>GameJson.Default.Level</c>, from a
/// <see href="https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/source-generation">JsonSerializerContext</see>
/// of your game.
/// </param>
public abstract class JsonAssetLoader<T>(JsonTypeInfo<T> type) : IAssetLoader<T> where T : class
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The file is not valid JSON for the type, or holds <c>null</c>.</exception>
    public T Load(Stream file) => JsonSerializer.Deserialize(file, type) ?? throw new JsonException("The file holds null.");
}
