// Copyright (c) KappaDuck.
// Licensed under the MIT license.

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed class AssetFolder(string name, string typeName, string fullName, string path)
{
    private readonly Dictionary<string, string> _names = [with(StringComparer.Ordinal)];

    internal List<AssetFile> Files { get; } = [];

    internal List<AssetFolder> Folders { get; } = [];

    internal string FullName { get; } = fullName;

    internal string Name { get; } = name;

    internal string Path { get; } = path;

    internal string TypeName { get; } = typeName;

    internal bool Has(string name)
        => Files.Exists(file => string.Equals(file.Name, name, StringComparison.Ordinal)) || Folders.Exists(folder => string.Equals(folder.Name, name, StringComparison.Ordinal));

    internal bool TryTake(string name, string path, out string owner)
    {
        if (_names.TryGetValue(name, out owner))
            return string.Equals(owner, path, StringComparison.Ordinal);

        _names.Add(name, path);
        owner = path;

        return true;
    }
}
