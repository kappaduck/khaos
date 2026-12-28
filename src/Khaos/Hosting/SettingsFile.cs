// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;
using System.Text.Json;

namespace KappaDuck.Khaos.Hosting;

internal sealed class SettingsFile(string path) : IConfigurationSource
{
    public IConfigurationProvider Build(IConfigurationBuilder builder) => new JsonProvider(path);

    private sealed class JsonProvider(string path) : JsonStreamConfigurationProvider(new JsonStreamConfigurationSource())
    {
        public override void Load()
        {
            if (!File.Exists(path))
                return;

            using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, 0);

            try
            {
                Load(file);
            }
            catch (Exception ex) when (ex is FormatException or JsonException)
            {
                throw new InvalidDataException($"The settings of '{path}' could not be read. {ex.Message}", ex);
            }
        }
    }
}
