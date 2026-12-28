// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Assets;

internal sealed class TextAssetLoader : IAssetLoader<string>
{
    public string Load(Stream file)
    {
        using StreamReader reader = new(file);
        return reader.ReadToEnd();
    }
}
