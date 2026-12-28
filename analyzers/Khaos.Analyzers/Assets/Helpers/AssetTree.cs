// Copyright (c) KappaDuck.
// Licensed under the MIT license.

using Microsoft.CodeAnalysis;

namespace KappaDuck.Khaos.Analyzers.Assets.Helpers;

internal sealed class AssetTree
{
    private const string TypePrefix = "Folder";

    private readonly HashSet<AssetConflict> _conflicts = [];

    private AssetTree(AssetClass @class)
    {
        Qualifier = @class.Namespace is null ? "global::" : $"{@class.Namespace}.";
        Root = new AssetFolder(@class.Name, @class.Name, @class.Name, @class.Folder);
    }

    internal IEnumerable<AssetConflict> Conflicts => _conflicts;

    internal string Qualifier { get; }

    internal AssetFolder Root { get; }

    internal static AssetTree Create(AssetClassFiles files)
    {
        AssetTree tree = new(files.Class);
        HashSet<string> drawn = new(files.Files.AsSpan().ToArray().Select(static file => file.Path), StringComparer.Ordinal);

        IEnumerable<AssetFile> placeholders = files.Class.Placeholders.AsSpan().ToArray()
            .Where(placeholder => !drawn.Contains(placeholder.Path))
            .Select(static placeholder => new AssetFile(string.Empty, placeholder.Path, AssetKind.Image(Path.GetExtension(placeholder.Path)), placeholder));

        IEnumerable<AssetFile> named = files.Files.AsSpan().ToArray().Select(static file => new AssetFile(string.Empty, file.Path, file.Kind, null));

        foreach (AssetFile file in named.Concat(placeholders).OrderBy(static file => file.Path, StringComparer.Ordinal))
            tree.Add(file);

        return tree;
    }

    internal IEnumerable<AssetFolder> AllFolders()
    {
        Stack<AssetFolder> folders = new();
        folders.Push(Root);

        while (folders.Count > 0)
        {
            AssetFolder folder = folders.Pop();
            yield return folder;

            for (int i = folder.Folders.Count - 1; i >= 0; i--)
                folders.Push(folder.Folders[i]);
        }
    }

    internal AssetFolder? FolderOf(INamedTypeSymbol type) => AllFolders().FirstOrDefault(folder => string.Equals(folder.TypeName, type.Name, StringComparison.Ordinal));

    internal string? FullNameOf(string path)
    {
        return AllFolders()
            .SelectMany(static folder => folder.Files.Select(file => (file.Path, Name: $"{folder.FullName}.{file.Name}")))
            .Where(file => string.Equals(file.Path, path, StringComparison.Ordinal))
            .Select(static file => file.Name)
            .FirstOrDefault();
    }

    private void Add(AssetFile file)
    {
        string[] parts = file.Path[(Root.Path.Length + 1)..^file.Kind.Extension.Length].Split('/');
        string?[] names = [.. parts.Select(static part => AssetPaths.NameOf(part))];

        if (Array.Exists(names, static name => name is null))
            return;

        AssetFolder folder = Root;

        for (int i = 0; i < parts.Length - 1; i++)
        {
            string name = names[i]!;
            string folderPath = $"{folder.Path}/{parts[i]}";

            if (!TryName(folder, name, folderPath))
                return;

            folder = Open(folder, name, folderPath);
        }

        string fileName = names[^1]!;

        if (TryName(folder, fileName, file.Path))
            folder.Files.Add(file with { Name = fileName });
    }

    private AssetFolder Open(AssetFolder parent, string name, string path)
    {
        AssetFolder? existing = parent.Folders.Find(folder => string.Equals(folder.Path, path, StringComparison.Ordinal));

        if (existing is not null)
            return existing;

        string prefix = ReferenceEquals(parent, Root) ? TypePrefix : parent.TypeName;
        AssetFolder folder = new(name, $"{prefix}_{name}", $"{parent.FullName}.{name}", path);

        parent.Folders.Add(folder);
        return folder;
    }

    private bool IsTakenByTheClass(string name)
        => string.Equals(name, Root.Name, StringComparison.Ordinal) || (AssetPaths.IsGameName(Root.Name) && AssetPaths.IsTakenByTheLibrary(name));

    private bool TryName(AssetFolder folder, string name, string path)
    {
        if (ReferenceEquals(folder, Root) && IsTakenByTheClass(name))
        {
            _conflicts.Add(new AssetConflict(path, name, null));
            return false;
        }

        if (folder.TryTake(name, path, out string owner))
            return true;

        _conflicts.Add(new AssetConflict(path, name, owner));
        return false;
    }
}
