// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace KappaDuck.Khaos.Assets;

/// <summary>
/// The base of a loader that reads JSON files into a type of your game.
/// </summary>
/// <typeparam name="T">The type a file gives, such as a level.</typeparam>
/// <param name="type">How to read the type, from a <c>JsonSerializerContext</c> of your game, such as <c>GameJson.Default.Level</c>.</param>
public abstract class JsonAssetLoader<T>(JsonTypeInfo<T> type) : IAssetLoader<T> where T : class
{
    /// <inheritdoc/>
    /// <exception cref="JsonException">The file is not valid JSON for the type, or holds <c>null</c>.</exception>
    public T Load(Stream file) => JsonSerializer.Deserialize(file, type) ?? throw new JsonException("The file holds null.");
}
